"""Plants faults between what a feature offers and what the item menu shows, and names who finds each. Usage: offered.py <built throwaway copy>"""
import re
import subprocess
import sys

root = sys.argv[1]
MENU = 'src/ThoughtTree.Client.App/Outline/ItemMenu.cs'
OFFERED = '.. offered.Select(ItemMenuEntry.Offered), .. importEntry]'
FAULTS = [
    ('a the menu drops an offered entry', MENU, OFFERED, '.. offered.Take(0).Select(ItemMenuEntry.Offered), .. importEntry]'),
    ('a2 the features\' commands are asked, but one is lost', 'src/ThoughtTree.Client.App/Parts/Menus/ItemCommands.cs', 'command.IsAvailableFor(items))', 'command.IsAvailableFor(items) && command.Name.Text != "export.open")'),
    ('b Export\'s line is gone, its folder is there', 'src/ThoughtTree.Client/Features.cs', '        new Export.ExportFeature(),\n', ''),
    ('c Export registers no menu entry', 'src/ThoughtTree.Client.App/Export/ExportParts.cs', '        .Offers(new ExportAnItem())\n', ''),
    ('d Import before the offered entries', MENU, OFFERED, '.. importEntry, .. offered.Select(ItemMenuEntry.Offered)]'),
    ('d2 an offered entry shows twice', MENU, OFFERED, '.. offered.Select(ItemMenuEntry.Offered), .. offered.Select(ItemMenuEntry.Offered), .. importEntry]'),
]
BROWSER = '|'.join(f'FullyQualifiedName~{name}' for name in ('.Export.', 'ItemMenu', '.General.', 'Tutorial'))
PROJECTS = [('tests/specify/ThoughtTree.Client.App.Specs', ''), ('tests/secure/ThoughtTree.Architecture.Rules', ''), ('tests/specify/ThoughtTree.Client.Specs', f' --filter "{BROWSER}"')]


def sh(command):
    return subprocess.run(command, shell=True, capture_output=True, text=True, cwd=root).stdout


for name, file, old, new in FAULTS:
    path = f'{root}/{file}'
    text = open(path).read()
    if old not in text:
        print('NOT APPLIED', name)
        continue
    open(path, 'w').write(text.replace(old, new, 1))
    out = sh('; '.join(f'dotnet build {project} --no-restore' for project, _ in PROJECTS))
    found = {}
    if ' error ' in out:
        print('NO BUILD', name, re.findall(r'error \w+: [^\[]*', out)[0][:200])
    else:
        out = sh('; '.join(f'dotnet test {project} --no-build{only}' for project, only in PROJECTS))
        for test in set(re.findall(r'^  Failed ThoughtTree\.([\w.]+)', out, re.M)):
            owner, _, scenario = test.rpartition('.')
            found.setdefault(owner, set()).add(scenario)
        print(f'{name} | {sum(map(len, found.values()))} red')
        for owner in sorted(found):
            print(f'    {owner}: {len(found[owner])}')
    open(path, 'w').write(text)
    sys.stdout.flush()
