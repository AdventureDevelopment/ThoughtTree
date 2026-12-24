export function decode(encoding, content, fatal) {
    try {
        return new TextDecoder(encoding, { fatal }).decode(content);
    } catch {
        return null;
    }
}
