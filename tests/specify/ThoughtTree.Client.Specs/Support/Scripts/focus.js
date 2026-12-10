function startsOfFocus({ title, note, branch, mark }) {
    const textStart = id => textStartOf(testElement(id));
    const firstMarkInBranch = document.querySelector(`${byTestId(branch)} ${byTestId(mark)}`).getBoundingClientRect();
    return { titleStart: textStart(title), noteStart: textStart(note), branchMarkStart: firstMarkInBranch.left };
}
