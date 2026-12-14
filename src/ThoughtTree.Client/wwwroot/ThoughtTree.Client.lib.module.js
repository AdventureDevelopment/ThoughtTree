export function beforeStart() {
    Blazor.registerCustomEventType('dragreport', { createEventArgs: event => event.detail });
    Blazor.registerCustomEventType('noteedit', { createEventArgs: event => event.detail });
    Blazor.registerCustomEventType('notecommand', { createEventArgs: event => event.detail });
}
