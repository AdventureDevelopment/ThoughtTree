using System.Globalization;

namespace ThoughtTree.Client.Specs.Support;

internal static class OutlinePageScripts
{
    public static string Helpers(double subPixel) => $$"""
        window.outlinePage = {
            subPixel: {{subPixel.ToString(CultureInfo.InvariantCulture)}},
            titleOf: element => element.tagName === 'TEXTAREA' ? element.value : element.querySelector('.untitled') ? '' : element.textContent.trim(),
            titleElementOf: (ids, title) => [...document.querySelectorAll(`[data-testid="${ids.title}"]`)]
                .find(element => window.outlinePage.titleOf(element) === title) ?? null,
            textStartOf: element => element.getBoundingClientRect().left + parseFloat(getComputedStyle(element).paddingInlineStart),
            nodeOfTitle: (ids, title) => window.outlinePage.titleElementOf(ids, title)?.closest(`[data-testid="${ids.node}"]`) ?? null,
            readNodeOfTitle: (ids, title, read) => {
                const node = window.outlinePage.nodeOfTitle(ids, title);
                return node ? read(node) : null;
            },
            colourOf: value => {
                const probe = document.createElement('span');
                probe.style.color = value;
                document.body.append(probe);
                const colour = getComputedStyle(probe).color;
                probe.remove();
                return colour;
            },
            pixelsOf: size => {
                const probe = document.createElement('div');
                probe.style.inlineSize = size;
                document.body.append(probe);
                const pixels = probe.getBoundingClientRect().width;
                probe.remove();
                return pixels;
            },
            isInside: (part, whole) => {
                const tolerance = window.outlinePage.subPixel;
                return part.top >= whole.top - tolerance && part.bottom <= whole.bottom + tolerance
                    && part.left >= whole.left - tolerance && part.right <= whole.right + tolerance;
            },
        };
        """;

    public const string ShownLines = """
        ids => [...document.querySelectorAll(`[data-testid="${ids.item}"]`)].map(item => {
            const itemOf = element => element.closest(`[data-testid="${ids.item}"]`);
            let depth = 0;
            for (let outer = itemOf(item.parentElement); outer; outer = itemOf(outer.parentElement)) {
                depth++;
            }
            const title = [...item.querySelectorAll(`[data-testid="${ids.title}"]`)].find(found => itemOf(found) === item);
            return { depth, title: window.outlinePage.titleOf(title), isEdited: title.tagName === 'TEXTAREA' };
        })
        """;

    public const string EditedLine = """
        ids => {
            const field = document.querySelector(`textarea[data-testid="${ids.title}"]`);
            const fieldStyle = getComputedStyle(field);
            return {
                lineBackground: getComputedStyle(field.closest(`[data-testid="${ids.node}"]`)).backgroundColor,
                outlineBackground: getComputedStyle(document.querySelector(`[data-testid="${ids.outline}"]`)).backgroundColor,
                fieldBackground: fieldStyle.backgroundColor,
                fieldBorder: fieldStyle.borderTopStyle,
                fieldOutline: fieldStyle.outlineStyle,
                caret: fieldStyle.caretColor,
                accent: window.outlinePage.colourOf('var(--accent)'),
            };
        }
        """;

    public const string LineOfTitle = """
        ({ ids, title }) => window.outlinePage.readNodeOfTitle(ids, title, line => {
            const outline = document.querySelector(`[data-testid="${ids.outline}"]`);
            const lineBox = line.getBoundingClientRect();
            return {
                start: lineBox.left - outline.getBoundingClientRect().left,
                width: lineBox.width,
                outlineWidth: outline.clientWidth,
                lineBackground: getComputedStyle(line).backgroundColor,
                outlineBackground: getComputedStyle(outline).backgroundColor,
                divider: getComputedStyle(line).borderBottomStyle,
            };
        })
        """;

    public const string MarkedAsSelected = """
        ids => {
            const titleOfNode = node => window.outlinePage.titleOf(node.querySelector(`[data-testid="${ids.title}"]`));
            return {
                selected: [...document.querySelectorAll(`[data-testid="${ids.item}"][aria-selected="true"]`)]
                    .map(item => titleOfNode(item.querySelector(`[data-testid="${ids.node}"]`))),
                tinted: [...document.querySelectorAll(`[data-testid="${ids.node}"]`)]
                    .filter(node => getComputedStyle(node).backgroundColor !== ids.transparent)
                    .map(titleOfNode),
            };
        }
        """;

    public const string MarksOfLine = """
        ({ ids, title }) => window.outlinePage.readNodeOfTitle(ids, title, line => {
            const style = getComputedStyle(line);
            return [style.outlineStyle, style.borderTopStyle, style.borderInlineStartStyle, style.borderInlineEndStyle];
        })
        """;

    public const string LinesOfTitle = """
        ({ ids, title }) => {
            const found = window.outlinePage.titleElementOf(ids, title);
            if (!found) {
                return null;
            }
            const style = getComputedStyle(found);
            const textHeight = found.clientHeight - parseFloat(style.paddingTop) - parseFloat(style.paddingBottom);
            return Math.round(textHeight / parseFloat(style.lineHeight));
        }
        """;

    public const string LineOfNote = """
        note => {
            const style = getComputedStyle(note);
            return {
                lines: Math.round(note.clientHeight / parseFloat(style.lineHeight)),
                isCutWithEllipsis: style.textOverflow === 'ellipsis' && note.scrollWidth > note.clientWidth + window.outlinePage.subPixel,
            };
        }
        """;

    public const string PartsOfNodeWithNote = """
        (node, ids) => {
            const box = id => node.querySelector(`[data-testid="${id}"]`).getBoundingClientRect();
            const mark = node.querySelector(`[data-testid="${ids.dot}"], [data-testid="${ids.arrow}"]`).getBoundingClientRect();
            const title = box(ids.title);
            const note = box(ids.note);
            const subPixel = window.outlinePage.subPixel;
            return {
                isTitleBesideMark: title.left >= mark.right - subPixel && title.top < mark.bottom,
                isNoteUnderTitle: note.top >= title.bottom - subPixel,
            };
        }
        """;

    public const string TitlesWithLineBreak = """
        ids => [...document.querySelectorAll(`[data-testid="${ids.title}"]`)]
            .map(window.outlinePage.titleOf)
            .filter(title => /[\r\n]/.test(title))
        """;

    public const string ClippedTitles = """
        ids => [...document.querySelectorAll(`[data-testid="${ids.title}"]`)]
            .filter(title => title.scrollHeight > title.clientHeight + window.outlinePage.subPixel)
            .map(window.outlinePage.titleOf)
        """;

    public const string TitlesDirectlyUnder = """
        ({ ids, title }) => {
            const item = window.outlinePage.titleElementOf(ids, title)?.closest(`[data-testid="${ids.item}"]`);
            if (!item) {
                return null;
            }
            const itemOf = element => element.closest(`[data-testid="${ids.item}"]`);
            return [...item.querySelectorAll(`[data-testid="${ids.title}"]`)]
                .filter(found => itemOf(itemOf(found).parentElement) === item)
                .map(window.outlinePage.titleOf);
        }
        """;

    public const string SlotsOfBar = """
        bar => [...document.querySelector(`[data-testid="${bar}"]`).children].map(slot => {
            const shownText = [...slot.childNodes]
                .filter(part => part.nodeType === Node.TEXT_NODE || (part.nodeType === Node.ELEMENT_NODE && part.getAttribute('aria-hidden') !== 'true'))
                .map(part => part.textContent)
                .join('')
                .trim();
            const box = slot.getBoundingClientRect();
            return {
                reservedFor: slot.dataset.reservedFor ?? null,
                label: slot.getAttribute('aria-label') ?? shownText,
                isButton: slot.tagName === 'BUTTON',
                width: box.width,
                height: box.height,
            };
        })
        """;

    public const string EndButtonOfBar = """
        bar => {
            const shown = document.querySelector(`[data-testid="${bar}"]`);
            const endButton = shown.lastElementChild;
            const button = endButton.getBoundingClientRect();
            const box = shown.getBoundingClientRect();
            const style = getComputedStyle(shown);
            const paddingEnd = parseFloat(style.paddingInlineEnd);
            return {
                gap: style.direction === 'rtl' ? button.left - (box.left + paddingEnd) : box.right - paddingEnd - button.right,
                isWhole: [...endButton.children].every(part => window.outlinePage.isInside(part.getBoundingClientRect(), button)),
            };
        }
        """;

    public const string SidewaysOverflow = """
        bar => {
            const shown = document.querySelector(`[data-testid="${bar}"]`);
            const root = document.documentElement;
            return {
                page: Math.max(0, root.scrollWidth - root.clientWidth),
                bar: Math.max(0, shown.scrollWidth - shown.clientWidth),
            };
        }
        """;

    public const string HeightOfBar = """
        ({ bar, touchTarget }) => ({
            shown: document.querySelector(`[data-testid="${bar}"]`).getBoundingClientRect().height,
            touchTargetWithDivider: window.outlinePage.pixelsOf(`calc(var(${touchTarget}) + var(--divider-width))`),
        })
        """;

    public const string IconOfEndButton = """
        ({ bar, iconId }) => {
            const icon = document.querySelector(`[data-testid="${bar}"]`).lastElementChild.querySelector(`[data-testid="${iconId}"]`);
            const box = icon.getBoundingClientRect();
            const drawing = icon.viewBox?.baseVal;
            return {
                size: Math.min(box.width, box.height),
                tokenSize: window.outlinePage.pixelsOf('var(--text-size-symbol-large)'),
                stroke: drawing ? parseFloat(getComputedStyle(icon).strokeWidth) * box.width / drawing.width : 0,
                isInside: window.outlinePage.isInside(box, icon.closest('button').getBoundingClientRect()),
            };
        }
        """;

    public const string IconsOfBar = """
        ({ bar, iconId }) => [...document.querySelectorAll(`[data-testid="${bar}"] button`)].map(button => {
            const symbol = button.querySelector(`svg[data-testid="${iconId}"]`);
            if (!symbol) {
                return { isIcon: false, width: 0, height: 0, stroke: 0, middle: 0, tokenSize: 0, tokenStroke: 0 };
            }
            const box = symbol.getBoundingClientRect();
            const scale = box.width / symbol.viewBox.baseVal.width;
            return {
                isIcon: true,
                width: box.width,
                height: box.height,
                stroke: parseFloat(getComputedStyle(symbol).strokeWidth) * scale,
                middle: box.top + box.height / 2,
                tokenSize: window.outlinePage.pixelsOf('var(--text-size-symbol-large)'),
                tokenStroke: parseFloat(getComputedStyle(document.documentElement).getPropertyValue('--icon-stroke-width')) * scale,
            };
        })
        """;

    public const string StemOfText = """
        textId => {
            const style = getComputedStyle(document.querySelector(`[data-testid="${textId}"]`));
            const magnified = 320;
            const canvas = document.createElement('canvas');
            canvas.width = magnified;
            canvas.height = magnified;
            const drawing = canvas.getContext('2d');
            drawing.font = `${style.fontWeight} ${magnified}px ${style.fontFamily}`;
            drawing.fillText('l', magnified / 4, magnified * 0.9);
            const row = drawing.getImageData(0, magnified / 2, magnified, 1).data;
            let ink = 0;
            for (let pixel = 3; pixel < row.length; pixel += 4) {
                ink += row[pixel] / 255;
            }
            return ink / magnified * parseFloat(style.fontSize);
        }
        """;

    public const string IconColoursOfBar = """
        ({ bar, part, iconId, colourToken }) => {
            const shown = document.querySelector(`[data-testid="${bar}"]`);
            const drawn = document.querySelector(`[data-testid="${part}"]`);
            const channels = colour => colour.match(/[\d.]+/g).slice(0, 3).map(Number);
            return {
                token: channels(window.outlinePage.colourOf(`var(${colourToken})`)),
                bar: channels(getComputedStyle(shown).backgroundColor),
                icons: [...drawn.querySelectorAll(`svg[data-testid="${iconId}"]`)].map(symbol => channels(getComputedStyle(symbol).stroke)),
            };
        }
        """;

    public const string LabelInItsBar = """
        ({ labelId, bars }) => {
            const label = document.querySelector(`[data-testid="${labelId}"]`);
            const text = document.createRange();
            text.selectNodeContents(label);
            const lineTops = new Set([...text.getClientRects()].map(line => Math.round(line.top)));
            const shown = text.getBoundingClientRect();
            const bar = label.closest(bars.map(bar => `[data-testid="${bar}"]`).join(','));
            return {
                lines: lineTops.size,
                isWhole: window.outlinePage.isInside(shown, label.closest('button').getBoundingClientRect())
                    && window.outlinePage.isInside(shown, bar.getBoundingClientRect()),
            };
        }
        """;

    public static string RootTextSizeOf(int percent) =>
        $"document.addEventListener('DOMContentLoaded', () => document.documentElement.style.fontSize = '{percent}%');";

    public static string MessageTimeOf(TimeSpan time) =>
        $"document.addEventListener('DOMContentLoaded', () => document.documentElement.style.setProperty('--message-time', '{time.TotalSeconds}s'));";

    public const string HoldsFocus = "element => element === document.activeElement";

    public const string MoreMenuLook = """
        ({ menu, bar }) => {
            const menuElement = document.querySelector(`[data-testid="${menu}"]`);
            menuElement.getAnimations().forEach(animation => animation.finish());
            const barElement = document.querySelector(`[data-testid="${bar}"]`);
            const menuStyle = getComputedStyle(menuElement);
            return {
                border: menuStyle.borderTopColor,
                strongDivider: window.outlinePage.colourOf('var(--divider-strong)'),
                background: menuStyle.backgroundColor,
                barBackground: getComputedStyle(barElement).backgroundColor,
                gap: barElement.getBoundingClientRect().top - menuElement.getBoundingClientRect().bottom,
            };
        }
        """;

    public const string MoreButtonLook = """
        button => ({ background: getComputedStyle(button).backgroundColor, selection: window.outlinePage.colourOf('var(--selection)') })
        """;

    public const string AnimationName = "element => getComputedStyle(element).animationName";

    public const string MenuEntryBoxes = """
        menu => {
            const touchTarget = window.outlinePage.pixelsOf('var(--touch-target)');
            return [...menu.querySelectorAll('[role="menuitem"]')].map(entry => {
                const box = entry.getBoundingClientRect();
                const label = entry.lastElementChild.getBoundingClientRect();
                return { height: box.height, touchTarget, gapBeforeLabel: label.left - box.left, gapAfterLabel: box.right - label.right };
            });
        }
        """;

    public const string FontsLoaded = "() => document.fonts.ready.then(() => undefined)";

    public const string TextsInAnotherFont = """
        family => [...document.querySelectorAll('body *')]
            .filter(element => [...element.childNodes].some(child => child.nodeType === Node.TEXT_NODE && child.textContent.trim()))
            .filter(element => !getComputedStyle(element).fontFamily.startsWith(`"${family}"`) && !getComputedStyle(element).fontFamily.startsWith(family))
            .map(element => element.textContent.trim())
        """;

    public const string FontIsLoaded = "family => document.fonts.check(`1rem \"${family}\"`) && [...document.fonts].some(face => face.family.replaceAll('\"', '') === family && face.status === 'loaded')";

    public const string FontFiles = """
        () => performance.getEntriesByType('resource')
            .map(entry => entry.name)
            .filter(name => name.endsWith('.woff2'))
            .map(name => ({ url: name, isOwnSite: new URL(name).origin === location.origin }))
        """;

    public const string WriteClipboard = "text => navigator.clipboard.writeText(text)";

    public const string ScrollToTheEnd = "element => { element.scrollTop = element.scrollHeight; }";

    public const string ScrollOffset = "element => element.scrollTop";

    public const string ShowsFocusRing = "element => element.matches(':focus-visible')";

    public const string InsideCountPlace = """
        ({ ids, count, menuButton, title }) => {
            const node = window.outlinePage.nodeOfTitle(ids, title);
            const titleBox = window.outlinePage.titleElementOf(ids, title).getBoundingClientRect();
            const countBox = node.querySelector(`[data-testid="${count}"]`).getBoundingClientRect();
            const menu = node.querySelector(`[data-testid="${menuButton}"]`);
            const rowEnd = menu ? menu.getBoundingClientRect().left : node.getBoundingClientRect().right;
            return { titleEnd: titleBox.right, countStart: countBox.left, countEnd: countBox.right, rowEnd };
        }
        """;

    public const string ChildMarkUnderParentTitle = """
        ({ ids, mark, parent, child }) => {
            const textStart = window.outlinePage.textStartOf(window.outlinePage.titleElementOf(ids, parent));
            const childMark = window.outlinePage.nodeOfTitle(ids, child).querySelector(`[data-testid="${mark}"]`).getBoundingClientRect();
            return { textStart, markStart: childMark.left };
        }
        """;

    public const string StartsOfFocus = """
        ({ title, note, branch, mark }) => {
            const textStart = id => window.outlinePage.textStartOf(document.querySelector(`[data-testid="${id}"]`));
            const firstMarkInBranch = document.querySelector(`[data-testid="${branch}"] [data-testid="${mark}"]`).getBoundingClientRect();
            return { titleStart: textStart(title), noteStart: textStart(note), branchMarkStart: firstMarkInBranch.left };
        }
        """;

    public const string PartAndFirstLine = """
        ({ ids, part, title }) => {
            const titleElement = window.outlinePage.titleElementOf(ids, title);
            const style = getComputedStyle(titleElement);
            const titleTop = titleElement.getBoundingClientRect().top + parseFloat(style.paddingTop);
            const partBox = window.outlinePage.nodeOfTitle(ids, title).querySelector(`[data-testid="${part}"]`).getBoundingClientRect();
            return { partMiddle: partBox.top + partBox.height / 2, firstLineMiddle: titleTop + parseFloat(style.lineHeight) / 2 };
        }
        """;

    public const string MarkColumn = """
        node => {
            const column = window.outlinePage.pixelsOf('var(--mark-column)');
            const mark = node.firstElementChild.getBoundingClientRect();
            return { column, width: mark.width, height: mark.height, rowHeight: node.clientHeight };
        }
        """;

    public const string MarkColours = """
        mark => ({ fill: getComputedStyle(mark).fill, leaf: window.outlinePage.colourOf('var(--mark-leaf)') })
        """;
}
