export async function copyTextOf(field) {
    try {
        await navigator.clipboard.writeText(field.value);
        return true;
    } catch {
        field.select();
        return false;
    }
}

export function showTheEnd(field) {
    field.scrollTop = field.scrollHeight;
}
