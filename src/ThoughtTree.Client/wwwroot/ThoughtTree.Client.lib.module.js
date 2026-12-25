import { watchTheFirstPicture } from './js/opening-and-pictures.js';
import { reportTitleCommands } from './js/title-field.js';

export function beforeStart() {
    watchTheFirstPicture();
    reportTitleCommands();
    Blazor.registerCustomEventType('dragreport', { createEventArgs: event => event.detail });
    Blazor.registerCustomEventType('noteedit', { createEventArgs: event => event.detail });
    Blazor.registerCustomEventType('notecommand', { createEventArgs: event => event.detail });
    Blazor.registerCustomEventType('titlecommand', { createEventArgs: event => event.detail });
}
