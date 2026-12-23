export const seconds = milliseconds => milliseconds >= 1000 ? `${(milliseconds / 1000).toFixed(1)} s` : `${Math.round(milliseconds)} ms`;

export const megabytes = bytes => `${(bytes / 1048576).toFixed(bytes < 10485760 ? 2 : 0)} MB`;
