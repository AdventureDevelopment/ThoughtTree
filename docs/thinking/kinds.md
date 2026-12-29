---
thoughttree-document: 1
---

# Which kinds of events and messages do we have?

And which do we plan, where do they live, where are they used?

## Tree events: what happened to my thoughts

Stored for good, later synced. The tree is worked out from them. They live in the core. The log writes a line for each; history, undo and sync will use them too. Names and data: docs/architecture.md, "Event types".

### They say which thoughts there are and where

The basic events. Source: ADR-016

#### A thought was created

`item.created`

**exists**

#### A title was changed

`item.title-changed`

**exists**

#### A note was changed

`item.note-changed`

**exists**

#### A thought was moved

`item.moved`

**exists**

#### A thought was archived or restored

`item.lifecycle-changed`

**exists**

#### A tree was archived or restored

`tree.lifecycle-changed`

**exists**

### They give a thought a special role

#### This is the inbox

`tree.inbox-set`

**exists**

#### This is the branch with the tags

`tree.tags-set`

**planned**

#### This is the branch with the relation types

`tree.relation-types-set`

**planned**

#### This is the type a new relation gets

`tree.default-relation-type-set`

**planned**

#### This is a template, or no longer

`item.template-set`, `item.template-removed`

**planned**

### They add something to a thought that I see

#### A tag was put on or taken off

`item.tagged`, `item.untagged`

**planned**

#### Two tags became one

`tag.joined`

**planned**

#### A relation was added, removed or restored

`relation.added`, `relation.removed`, `relation.restored`

**planned**

#### A relation got another type or a note

`relation.type-changed`, `relation.note-changed`

**planned**

#### A relation type was described

`relation-type.set`: its reverse name, and whether it reads the same both ways

**planned**

#### A theme was chosen

`theme.set`, for a thought or the whole tree

**planned**

#### A view was saved or removed

`view.set`, `view.removed`

**planned**

### They only record that something happened

The tree looks the same afterwards. Source: ADR-078

#### A thought was exported

`item.exported`. Export uses it for "as last time". The only one that lives in a feature's folder.

**exists**

#### The whole tree was exported

`tree.exported`

**planned**

### They take content away for good

Source: ADR-091

#### What I wrote was erased

`item.content-erased`, `tree.content-erased`

**planned**

### They are about the tree itself, its devices and people

#### A device joined

`device.joined`

**planned**

#### A device or a person got another name

`device.label-changed`, `user.name-changed`

**planned**

#### A feature of the tree was switched on or off

`tree.feature-changed`

**planned**

#### The tree got another server

`tree.server-changed`

**planned**

## App events: what just happened on the screen

Short-lived, only on this device, never stored. So far mainly Export works this way. Listeners know only the form, not who sent it.

### The user did something

For example a format was chosen. The message at the bottom goes away.

**exists**

### A sheet is wanted

The sheets open it by its name, without knowing whose it is.

**exists**

### A sheet is done

Confirmed or closed.

**exists**

### Work has ended

Brings a message along: saved, or not saved.

**exists**

### A tree event was written

The bridge between both kinds: it brings the tree it led to.

**exists**

### Back is meant for the topmost thing

Whoever is on top closes itself.

**exists**

### Sorting is on

From the architecture draft.

**planned**

### These thoughts are picked

From the architecture draft.

**planned**

### A thought was dropped here

From the architecture draft.

**planned**

### The app is back, with what was saved

From the architecture draft, called "rehydrate" there.

**planned**

## What the app tells me

Either an action has happened, or something is so. An action is a result for the one who did it, and news for everyone else. What is so is a notice.

### An action has happened: a result or news

Anna's action has triggered the event too. It is the same action and the same stored events on every device. Only who looks at it differs.

#### For the one who did it, on this device: a result

"3 thoughts exported", or "the file couldn't be saved". It goes at my next action. The feature reports it only where the action was done; it doesn't travel to other devices.

**exists**

##### One action, one result, not one per stored event

Archiving three thoughts writes three events and shows one line. Capturing tells me only when the sheet closes (D-203).

##### "Nothing happened" is a result too

"You're at the start" (D-131).

##### Which results get a wording? Still open

###### Suggested: only if I couldn't see it, if it didn't work, if it may surprise me, or if Undo is worth offering

The feature decides, this is its guideline. A result without a wording has to say so on purpose, so that a test can tell it from a forgotten text.

###### The fourth case: the app did something I might not have expected

I type `Title ## text`, and the text leaves the title. I can see it under the title, but the message explains it: "Moved to the note" (D-78). Or my finger slips while dragging (D-89).

#### For everyone else: news

"Anna archived 'Slow travel' and 4 items inside." Each device makes it from the stored events that arrive. Suggested: my own tablet counts too, since what matters is whether it happened here.

**planned**

##### Who is responsible for making news from tree events?

###### A part of its own, News

It groups what arrived by action and shows it. It knows no feature.

###### Did it come from elsewhere? The part that receives knows

By file first, through the server later.

###### What does it mean, and is it worth telling? The feature knows

It brings the wording for its own events, or says on purpose that there is none.

##### Not needed before sync or sharing

For the exchange by file the one line is enough: "7 new or changed items from Phone" (D-21).

##### Where does it show, and when does it go? Still open

"Changed recently" in the search is a quiet place that is already decided (D-98, D-103).

### Something is so: a notice

The app has noticed it, no action is behind it. "Storage almost full." Something like an alert, but calm. It goes when the cause is gone, or when I dismiss it.

**planned**

#### I can dismiss it

#### It comes back only when something changes, or when I try the same thing again and it still doesn't work

For example adding a new thought without enough space. The reminder to export comes back after its interval (D-126).

#### It has to remember two things

Whether the cause is there, and whether I dismissed it.

#### Is "Later" at "A new version is ready" the same as dismissing?

Today it keeps the notice (D-181).

### If a message needs a button, it is a command added to it by the feature

**planned**

#### The same commands as in the menu

A command brings its name and knows whether it is possible right now. Tapping it is an action of mine: the log writes it, the message goes.

#### It has to know which thought the result is about

In the menu that is the selected thought. Here it is the one of the result, even if I selected another one since.

#### A notice can have one too

"Storage almost full" with "What can I do?"

#### Whether to offer Undo is the feature's knowledge too

##### Can it be undone? The undo part knows

If it can't be undone any more, the button doesn't show.

##### Is it worth offering? The feature knows

Archive takes everything inside along. For a changed title a button would be noise.

##### The feature only says "offer undo with this"

A general form. How undoing works and who does it, it need not know. The button undoes exactly this action, even if something else happened since.

##### The app's own Undo stays as it is

It works with or without a message.

### Give each message an ID, the normal way to say it in the user's language

How does that fit here?

**planned**

#### The ID sits between the result and the wording

The feature reports `export.done` with its values: 3 thoughts, "Ideas.md". Each language has a text for the ID. The message area looks it up and puts the values in.

#### Today three things say which message it is

A type in the code, a name for the log and a key for the text. One ID would be enough.

#### The display needs only the ID and the values

Not the feature's own event. So the separate message types can go.

#### The log writes the ID without the values

File names and titles don't belong in there.

#### The ID names what happened, not the text

The wording can change, the ID stays.

#### "1 thought" or "3 thoughts" is the wording's choice

#### A notice has an ID too

`storage.almost-full`. The app remembers by it which one I dismissed.

#### A missing text or a wrong value shows only while the app runs

A test has to check that every ID has its English text and that the values fit. If a translation is missing all the same, the English default helps out. For German a rule already finds every missing text. Not tried.

#### Each message has a default text in English, shown when no translation is found

#### The wording: how I am told

In my language, perhaps with a button. It belongs to the feature's display.

#### The message area: the place on the screen

Shows the wording of the latest result and clears it at my next action. It knows no feature.

### What if two results arrive close together, and one offers Undo?

I archive something, and a slow export finishes in that moment. Today the new message replaces the old one, and the Undo button is gone.

#### When more messages arrive, we show more than one

Later. For now the newest one is enough.

##### Then the first one keeps its Undo beside the second

### What doesn't belong here

#### A question to me

"Add as a further tree?" is a sheet.

#### A log line

For finding faults, not for me while I work.

### What exists in the new code?

On the Export branch (#100), read on 2026-12-29. Not yet in `main`.

#### There

##### The result

"Work has ended" is a form of its own. Export uses it for "exported" and "file not saved".

##### The message area

Shows the latest one, clears it at the next action and knows no feature.

##### The wording comes from the feature

Export brings its texts in English and German. If a German one is missing, the English one shows.

##### The log hears it too

Export doesn't know about that.

#### Half there

##### The ID

Three things still say which message it is: a type, a name for the log and a key for the text. Export's result brings its message along.

##### Commands

They exist for the menu, not yet for a button in a message.

##### The older messages

Captured, moved, imported and log copied use the new message area. But they say "show this message" instead of reporting a result, and their texts are together in one shared file.

#### Not there

##### Notices

No "Storage almost full", no reminder to export, no dismissing.

##### News

Nothing receives changes from elsewhere yet.

##### Undo in the app

Only typing in a note can be undone.

## Commands: what I want

"Archive this!" is a wish and can be refused. "Was archived" is a fact. So a command is not an event, it leads to some.

## Log lines: only written along the way

For finding faults. Nothing listens to them.

# Who works out what a tag means?

I tag "Book X" with "Reading" on the phone. On the tablet I archive "Book X" and put "Reading" under "Hobby". Who works out which thoughts still show the tag, and that "Hobby" finds the book?

## The core does it all

All in one place. But every new feature changes the core, and none can be taken off cleanly.

## The core works out the structure, each feature its own events

The core hands over the events in the agreed order, and the tree. Tags works out its part from them. Suggested, not decided and not tried.

### What does it cost?

#### The core has to ask the feature how an event is undone

**discarded**: Undoing writes an ordinary new event, and somebody has to know which one either way

#### The core has to ask the feature what there is to erase

**discarded**: What I wrote is kept apart from the event, always in the same form

#### Export has to know Tags to write them along

**discarded**: Export needs that either way; with a form it need not know Tags

#### If a feature is taken off, its events stay

**discarded**: Older apps already have to keep and skip events they don't know

#### I challenge these costs. Think again

#### The core changes once, so that features can sign up

#### Each feature has to keep its result

Searching all events for every row would probably be too slow. Not measured.

#### A forgotten sign-up would go unnoticed

A test has to find it.

## The core knows a general "something is attached to a thought"

A tag, a relation between two thoughts and a view are very different. We would guess the form too early.

## Still open

### Is "only records something" a kind of its own, with just two events in it?

### Is a special role part of the structure, or does it belong to its feature?

The inbox is in the core. Would the branch with the tags belong to Tags?

### Who knows what an export had seen?

An import that updates from files asks for it. It shouldn't have to know Export for that.
