"""Plants 15 faults, one at a time, in a throwaway copy and names the scenarios that find each. Usage: faults.py <built throwaway copy>"""
import subprocess,sys,re
root=sys.argv[1]
A='src/ThoughtTree.Client.App/'
F=[('menu opens on its last entry',A+'Outline/ItemMenu.cs','Highlight<ItemMenuEntry>.First([ItemMenuEntry.Focus, .. link, .. offered.Select(ItemMenuEntry.Offered), .. importEntry])','Highlight<ItemMenuEntry>.First([ItemMenuEntry.Focus, .. link, .. offered.Select(ItemMenuEntry.Offered), .. importEntry]).Previous()'),
('Open link after the offered entries',A+'Outline/ItemMenu.cs','.. link, .. offered.Select(ItemMenuEntry.Offered),','.. offered.Select(ItemMenuEntry.Offered), .. link,'),
('Focus not first',A+'Outline/ItemMenu.cs','[ItemMenuEntry.Focus, .. link, .. offered.Select(ItemMenuEntry.Offered), .. importEntry]','[.. link, .. offered.Select(ItemMenuEntry.Offered), ItemMenuEntry.Focus, .. importEntry]'),
('Import before the offered entries',A+'Outline/ItemMenu.cs','.. offered.Select(ItemMenuEntry.Offered), .. importEntry]','.. importEntry, .. offered.Select(ItemMenuEntry.Offered)]'),
('Import offered while one is added',A+'Outline/ItemMenu.cs','ImportEntryState.HiddenWhileAdding => []','ImportEntryState.HiddenWhileAdding => [ItemMenuEntry.Import]'),
('Import never offered',A+'Outline/ItemMenu.cs','ImportEntryState.Offered => [ItemMenuEntry.Import]','ImportEntryState.Offered => []'),
('Open link never offered',A+'Outline/ItemMenu.cs','? [ItemMenuEntry.OpenLink(target)]','? (target is null ? [ItemMenuEntry.OpenLink(target!)] : [])'),
('offered entries left out',A+'Outline/ItemMenu.cs',' .. offered.Select(ItemMenuEntry.Offered),',' .. offered.Take(0).Select(ItemMenuEntry.Offered),'),
('an entry shows twice',A+'Outline/ItemMenu.cs','.. importEntry]));','.. importEntry, .. importEntry]));'),
]
def sh(c): return subprocess.run(c,shell=True,capture_output=True,text=True,cwd=root).stdout
extra=[('menu stays closed after a title is saved',A+'Outline/OutlineScreen.cs','this.state.End(this.context).OpenItemMenu(this.context)','(this.state is EditingLine ? this.state.End(this.context) : this.state.End(this.context).OpenItemMenu(this.context))'),
('no way around the ends of the menu',A+'Outline/Highlight.cs','(this.Index + step + this.Entries.Count) % this.Entries.Count','Math.Clamp(this.Index + step, 0, this.Entries.Count - 1)'),
('menu in Focus without the offered entries',A+'Outline/Browsing.cs','context.Commands.AvailableFor(ItemsInQuestion.Selected(item))','(context.Root is null ? context.Commands.AvailableFor(ItemsInQuestion.Selected(item)) : [])'),
('an import does not wait behind a sheet of a feature',A+'Outline/Covered.cs','    public override Browsing End(','    public override bool TakesASheet() => true;\n\n    public override Browsing End('),
('Back writes a second log line',A+'Outline/OutlineScreen.cs','                this.context.CloseSheet();\n                break;\n            case SheetArrival.OpenC','                this.context.Log.Did(MenuLines.CloseItemMenu);\n                this.context.CloseSheet();\n                break;\n            case SheetArrival.OpenC'),
('a blank line missing in the tutorial text','src/ThoughtTree.Client/Outline/TutorialTexts.resx','\n\n#### ','\n#### ')]

for n,f,a,b in F+extra:
    p=root+'/'+f; s=open(p).read()
    if a not in s: print('NOT APPLIED',n); continue
    open(p,'w').write(s.replace(a,b,1))
    o=sh('dotnet build tests/specify/ThoughtTree.Client.Specs --no-restore 2>&1; dotnet build tests/specify/ThoughtTree.Client.App.Specs --no-restore 2>&1')
    if ' error ' in o: print('NO BUILD',n,re.findall(r'error \w+: [^\[]*',o)[0][:150])
    else:
        o=sh('dotnet test tests/specify/ThoughtTree.Client.App.Specs --no-build 2>&1; dotnet test tests/specify/ThoughtTree.Client.Specs --no-build --filter "FullyQualifiedName~ShowingTheItemMenuSpecs|FullyQualifiedName~Tutorial|FullyQualifiedName~General" 2>&1')
        r=sorted({m for m in re.findall(r'^  Failed ThoughtTree\.Client\.(?:App\.)?Specs\.(\S+?)\(',o,re.M)})
        print(n,'|',len(r),'|','; '.join(x.split('.',1)[1] if '.' in x else x for x in r)[:900])
    open(p,'w').write(s); sys.stdout.flush()
