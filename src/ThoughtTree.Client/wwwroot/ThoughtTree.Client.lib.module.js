export function beforeStart() {
    Blazor.registerCustomEventType('dragreport', { createEventArgs: event => event.detail });
}
