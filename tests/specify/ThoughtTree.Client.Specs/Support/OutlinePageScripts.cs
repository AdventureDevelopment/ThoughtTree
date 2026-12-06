namespace ThoughtTree.Client.Specs.Support;

internal static class OutlinePageScripts
{
    public const string Helpers = """
        window.outlinePage = {
            titleOf: element => element.tagName === 'TEXTAREA' ? element.value : element.querySelector('.untitled') ? '' : element.textContent.trim(),
            titleElementOf: (ids, title) => [...document.querySelectorAll(`[data-testid="${ids.title}"]`)]
                .find(element => window.outlinePage.titleOf(element) === title) ?? null,
            nodeOfTitle: (ids, title) => window.outlinePage.titleElementOf(ids, title)?.closest(`[data-testid="${ids.node}"]`) ?? null,
            colourOf: value => {
                const probe = document.createElement('span');
                probe.style.color = value;
                document.body.append(probe);
                const colour = getComputedStyle(probe).color;
                probe.remove();
                return colour;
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
        ({ ids, title }) => {
            const line = window.outlinePage.nodeOfTitle(ids, title);
            if (!line) {
                return null;
            }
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
        }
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
        ({ ids, title }) => {
            const line = window.outlinePage.nodeOfTitle(ids, title);
            if (!line) {
                return null;
            }
            const style = getComputedStyle(line);
            return [style.outlineStyle, style.borderTopStyle, style.borderInlineStartStyle, style.borderInlineEndStyle];
        }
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

    public const string TitlesWithLineBreak = """
        ids => [...document.querySelectorAll(`[data-testid="${ids.title}"]`)]
            .map(window.outlinePage.titleOf)
            .filter(title => /[\r\n]/.test(title))
        """;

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
            const probe = document.createElement('div');
            probe.style.height = 'var(--touch-target)';
            document.body.append(probe);
            const touchTarget = probe.getBoundingClientRect().height;
            probe.remove();
            return [...menu.querySelectorAll('[role="menuitem"]')].map(entry => {
                const box = entry.getBoundingClientRect();
                const label = entry.lastElementChild.getBoundingClientRect();
                return { height: box.height, touchTarget, labelStart: label.left - box.left, labelEnd: box.right - label.right };
            });
        }
        """;

    public const string InsideCountPlace = """
        ({ ids, count, title }) => {
            const node = window.outlinePage.nodeOfTitle(ids, title);
            const titleBox = window.outlinePage.titleElementOf(ids, title).getBoundingClientRect();
            const countBox = node.querySelector(`[data-testid="${count}"]`).getBoundingClientRect();
            return { titleEnd: titleBox.right, countStart: countBox.left, countEnd: countBox.right, rowEnd: node.getBoundingClientRect().right };
        }
        """;

    public const string ChildMarkUnderParentTitle = """
        ({ ids, mark, parent, child }) => {
            const title = window.outlinePage.titleElementOf(ids, parent);
            const textStart = title.getBoundingClientRect().left + parseFloat(getComputedStyle(title).paddingInlineStart);
            const childMark = window.outlinePage.nodeOfTitle(ids, child).querySelector(`[data-testid="${mark}"]`).getBoundingClientRect();
            return { textStart, markStart: childMark.left };
        }
        """;

    public const string MarkColumn = """
        node => {
            const probe = document.createElement('div');
            probe.style.width = 'var(--mark-column)';
            document.body.append(probe);
            const column = probe.getBoundingClientRect().width;
            probe.remove();
            const mark = node.firstElementChild.getBoundingClientRect();
            return { column, width: mark.width, height: mark.height, rowHeight: node.clientHeight };
        }
        """;

    public const string MarkColours = """
        mark => ({ fill: getComputedStyle(mark).fill, leaf: window.outlinePage.colourOf('var(--mark-leaf)') })
        """;
}
