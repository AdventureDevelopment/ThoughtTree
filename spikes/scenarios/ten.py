"""Plants a fault for each of the ten menu scenarios, then three changes D-167 allows. Usage: ten.py <built throwaway copy>
A fault names the scenarios that find it; an allowed change must leave all ten green. The one test of the real app is run too."""
import re
import subprocess
import sys

root = sys.argv[1]
O = 'src/ThoughtTree.Client.App/Outline/'
D = 'tests/specify/ThoughtTree.Client.App.Specs/Support/Device.cs'
ALL = '[ItemMenuEntry.Focus, .. link, .. offered.Select(ItemMenuEntry.Offered), .. importEntry]'
IMPORTED = 'context.IsAddingItems() ? ImportEntryState.HiddenWhileAdding : ImportEntryState.Offered'
FAULTS = [
    ('1 next: Open link stands last', O + 'ItemMenu.cs', ALL, '[ItemMenuEntry.Focus, .. offered.Select(ItemMenuEntry.Offered), .. importEntry, .. link]'),
    ('2 past the last: the menu stops at its end', O + 'Highlight.cs', '(this.Index + step + this.Entries.Count) % this.Entries.Count', 'Math.Min(this.Index + step + (this.Index + step < 0 ? this.Entries.Count : 0), this.Entries.Count - 1)'),
    ('3 previous from the first: the menu stops at its start', O + 'Highlight.cs', '(this.Index + step + this.Entries.Count) % this.Entries.Count', 'Math.Max(this.Index + step, 0) % this.Entries.Count'),
    ('4 opens: a selected item does not open the menu', O + 'OutlineScreen.cs', 'this.state.End(this.context).OpenItemMenu(this.context)', '(this.state is Browsing ? this.state : this.state.End(this.context).OpenItemMenu(this.context))'),
    ('5 editing: the menu stays closed after the title is saved', O + 'OutlineScreen.cs', 'this.state.End(this.context).OpenItemMenu(this.context)', '(this.state is EditingLine ? this.state.End(this.context) : this.state.End(this.context).OpenItemMenu(this.context))'),
    ('6 new title: it is thrown away and the menu opens on the item before', O + 'OutlineScreen.cs', 'this.state.End(this.context).OpenItemMenu(this.context)', '((this.state is LineState { Edited: NewLine } line ? line.Cancel(this.context) as Browsing : this.state.End(this.context))!).OpenItemMenu(this.context)'),
    ('7 Open link: never offered', O + 'ItemMenu.cs', '? [ItemMenuEntry.OpenLink(target)]', '? (target is null ? [ItemMenuEntry.OpenLink(target!)] : [])'),
    ('8 picture: its address counts as a link', 'src/ThoughtTree.Client.App/Markdown/FirstLinkFinder.cs', 'Visit(InlineText.Picture picture) => null', 'Visit(InlineText.Picture picture) => LinkTarget.Parse("https://example.org/")'),
    ('9 import: offered again while one is added', O + 'ItemMenu.cs', 'ImportEntryState.HiddenWhileAdding => []', 'ImportEntryState.HiddenWhileAdding => [ItemMenuEntry.Import]'),
    ('10 Focus: Import is missing there', O + 'Browsing.cs', IMPORTED, 'context.IsAddingItems() || context.Root is not null ? ImportEntryState.HiddenWhileAdding : ImportEntryState.Offered'),
    ('9b import: the offered entries are missing while one is added', O + 'Browsing.cs', 'context.Commands.AvailableFor(ItemsInQuestion.Selected(item))', '(context.IsAddingItems() ? [] : context.Commands.AvailableFor(ItemsInQuestion.Selected(item)))'),
    ('10b Focus: the offered entries are missing there', O + 'Browsing.cs', 'context.Commands.AvailableFor(ItemsInQuestion.Selected(item))', '(context.Root is null ? context.Commands.AvailableFor(ItemsInQuestion.Selected(item)) : [])'),
]
PLANTED = 'WithNothingBut([new ThoughtTree.Testing.General.PlantedSheet(CommandName.Of("map.open"), SheetName.Of("map"))])'
ALLOWED = [
    ('an entry comes after Open link, as Map', [(D, 'WithNothingBut([])', PLANTED)]),
    ('an entry comes after Import, as Archive', [(D, 'WithNothingBut([])', PLANTED), (O + 'ItemMenu.cs', ALL, '[ItemMenuEntry.Focus, .. link, .. importEntry, .. offered.Select(ItemMenuEntry.Offered)]')]),
    ('Import is no longer fixed in the menu', [(O + 'ItemMenu.cs', ' .. importEntry]', ' .. importEntry.Take(0)]')]),
]


def run(name, changes):
    before = {}
    for file, old, new in changes:
        path = f'{root}/{file}'
        text = open(path).read()
        before.setdefault(path, text)
        if old not in text:
            print('NOT APPLIED', name)
            return
        open(path, 'w').write(text.replace(old, new, 1))
    out = subprocess.run('for p in App.Specs Specs; do dotnet build tests/specify/ThoughtTree.Client.$p --no-restore; done; dotnet test tests/specify/ThoughtTree.Client.App.Specs --no-build;'
                         ' dotnet test tests/specify/ThoughtTree.Client.Specs --no-build --filter FullyQualifiedName~ShowingTheItemMenuSpecs', shell=True, capture_output=True, text=True, cwd=root).stdout
    for path, text in before.items():
        open(path, 'w').write(text)
    if ' error ' in out:
        print('NO BUILD', name, re.findall(r'error \w+: [^\[]*', out)[0][:200])
        return
    red = sorted({match for match in re.findall(r'^  Failed ThoughtTree\.Client\.(?:App\.)?Specs\.\w+\.(\S+?)\(', out, re.M)})
    print(f'{name} | {len(red)} red', *red, sep='\n    ', flush=True)


for name, file, old, new in FAULTS:
    run(name, [(file, old, new)])
print('--- allowed changes')
for name, changes in ALLOWED:
    run(name, changes)
