---
thoughttree-document: 1
---

# Who draws the circle?

While I tick several thoughts, each one shows a circle. Whose job is that?

## Every row offers places, and features fill them

**discarded**: Opening 10,000 thoughts took 9.2 seconds instead of 2.3

## The outline draws the circle itself

**discarded**: I'm not sure the outline draws the circle. Maybe it triggers the decoration.

replaced by → The outline asks around what each thought looks like

## The outline asks around what each thought looks like

**discarded**: I think I stumbled about because of the principle Tell, don't ask

replaced by → Decorations tells each thought what it looks like

### Claude had copied it wrongly from VS Code

There, the file tree doesn't ask at all. A part in between does the work.

### Don't decide for someone else what it could decide itself

## Decorations tells each thought what it looks like

Features sign up with it, and the outline doesn't know it.

**holds**: Measured with 10,000 thoughts: a tick takes less than half a millisecond

because of → Don't decide for someone else what it could decide itself

## Ticking is a feature of its own and brings the circle

**holds**: I have the feeling it's its own think, apart from outline

### "Sorting is on" is all the others get to know

Each decides for itself what that means.

# How do I keep the why?

Discarded thoughts are part of the outcome, but only with the reason.

## The why is a note on the tag of this thought

replaced by → A why on a change, like a commit message

### Tagged again, it starts afresh

**holds**: The old why stays in the history

## Where does a thought come from?

Reminds me of my wish to interact with Zotero for source management.

### Claude's events come from Claude, as a device of its own

**holds**: For now

#### Maybe we have to differentiate further, since I write in the conversation too

answered by → We have a concept for that: several users in one tree

##### Who wrote it down is not the same as whose thought it is

## Why did something change?

New. Rewording has a reason too.

replaced by → A why on a change, like a commit message

## A why on a change, like a commit message

**holds**

### What happens when I change a why that three thoughts share?

#### Only this one changes

**discarded**: A why is never edited

#### All three change

**discarded**: A why is never edited

#### The app asks

**discarded**: A why is never edited

#### It's a new commit with a new why. The history stays

**holds**

# Thinking about ThoughtTree within ThoughtTree

Eat my own dog food.

## How can Claude use ThoughtTree to capture our conversations?

### Claude writes my tree

**discarded**: Then it isn't my thinking any more. Building the structure is the thinking

### Claude hands over raw material, I place it

Claude writes down the question, the answers and what was discarded. Where it belongs and what stays is up to me.

### I give Claude a branch as context before it suggests anything

### The events are the file, the tree is worked out from them

New thoughts are added at the end. The path stays, not only the result.

**holds**: That's what I hoped for the first time I came up with that idea! It wasn't clear enough for me to formulate

#### All our thinking in one event store

**holds**

#### With the changes in it, like a git repo

A why that is missing gets a change event of its own.

**holds**

### Where does this file live?

#### In a private repository

**discarded**: It belongs to ThoughtTree and demonstrates eat your own dog food

#### In the public repository of ThoughtTree

**holds**: It belongs to ThoughtTree and demonstrates eat your own dog food

##### Anything that doesn't belong to ThoughtTree stays out

### How do we ensure that discussions like today get into the store?

#### After each topic that is finished

**discarded**: Claude doesn't know when a topic is done

#### Write each thought down right away, sort it later

Before the answer. Everything starts as open, and a decision is a later event with its why.

**holds**

##### A topic is a place in the tree, not something that has to be finished

#### A script reminds Claude when nothing was written

It only checks whether there was a message from me, and a new event or a "nothing to record".

**postponed**: First it has to be shown that such scripts run in a new cloud session

# Why does every feature need so much tidying up afterwards?

## Cross-cutting concerns are an aspect of their own

Logging, for example, runs through all features and belongs to none of them.

**holds**

led to → Decorations tells each thought what it looks like

## The architecture tests check the layers, not the features among each other

So features could come to know each other in a circle, and no test noticed.

**holds**

## Start again from scratch, with the rules found so far?

**open**: Thinking more about it, starting anew becomes more compelling

### Move one feature first, then decide

**holds**

#### Export as the first one

#### Import as the first one

**postponed**

##### Import the events first, readable files later

**holds**: It keeps the history

#### Export first, inside the running app, with Fluxor as the base

Keep the newly found specs. Throw away the plan. Use the words and concepts from the architecture draft.

**holds**

### It comes clean from the start

No special rules for old code would be needed.

### Only the client is built anew

The Domain, the scenarios, the decisions and the look come along.

### Agents copy what they find

In a clean app they copy clean code.

### Did we consider all angles?

#### Does it cure the cause?

The tangle came from missing rules, not from old code.

#### Does it push back the day I can think in ThoughtTree?

#### Where does the size come from?

The fast version of the app is over its limit, and nobody knows why yet.

#### Is Blazor still the right foundation?

If we start anew, this is the cheapest moment to ask.

#### Does the new architecture hold on a real phone?

tried in → The spike on my phone

#### What gets lost that no scenario covers?

#### An independent reader makes the case against it

#### The spike on my phone

## A shared layer under the features

**discarded**: It's layered architecture, like put everything in shared and all is well

## There are known solutions to these problems

Redux for the state, smart and dumb components.

**holds**

# AI as a co-worker?

## We have a concept for that: several users in one tree

### The conversation is a device of mine, Claude has its own

So each event says whose thought it is, without an extra field.

### Claude writes down what I said, in my name

When importing, I would have to say: yes, I said that.

### Someone who contributes but cannot read along

A colleague who sends a file with their thoughts would be the same.

### A book is something else

It does not write along. It is a source to link to.

## It is a use case for my idea of several users

## Was I too strict to exclude AI as harshly as I did?

### AI as a function of the app stays out

It sees everything, works unasked, and its text looks like mine. Building the structure is the thinking.

### AI as a co-worker is something different

It sees only what I hand over, contributes when I ask, has its name on every thought, and I decide what becomes of it.

### Perhaps the rule needs no loosening

The app takes in thoughts from another user, whoever that is. It has no AI in it.

### The danger is convenience

With a button "Send to Claude", the co-worker would become a function after all.

## What should a co-worker never be allowed to do in my tree?

**open**

## ThoughtTree as another UI for AI

### A tree instead of a chat

I answer at the thought itself: discard one, ask further about another, leave a third until tomorrow. Nothing scrolls away.

### It is a different product from a place for my own thinking

AI can be one of those I think with, not the purpose.

## An MCP for ThoughtTree

A way for Claude to read and add without carrying files.

### It would have to run on one of my devices, and with the key it sees everything

The server only has the encrypted tree.

answered by → A tree that we share

### The file with our conversations is the simplest version of it

If it proves itself, we know what more is needed.

## A tree that we share

That's how co-workers come in.

### Each tree has its own key, so my other trees stay closed

What is worth keeping, I take over into my own tree.

# Which decisions need me?

## Only those that are important

Not just some behaviour that can easily be changed later.

**holds**

because of → We only weigh for long where there's no way back

## We only weigh for long where there's no way back

# Where does the stored event of a feature live?

## In the feature's folder, in the core too

Leave it in Export's folder.

**holds**: Our rule says folders by feature, with the same names in every project (ADR-054)

## With the events of the outline

**discarded**: It goes against that rule, and the outline would have to know Export

## It stays when the feature goes

Stored events last and are synced. Without the feature nobody understands this one any more, and two of our tests say so.

**open**

# What does a red test tell me?

## Something about our code

Our tests work great. Solving the problems they bring up by changing the tests is the wrong way.

**holds**

### Rewrite the tests or move them

**discarded**: It takes the test for the fault and never looks at the code

### Never even ask whether a test may change

**discarded**: It forbids a question instead of saying what comes first. Sometimes a test really is wrong

### First the code. If it was the test after all, say so openly, one at a time

**holds**

## Ten menu scenarios turn red with every new entry

Each writes out the whole menu along the way. By their titles, none of them is about Export.

### One test may fail, because it tests that everything is there that should be

**holds**

#### A list in the test says what must be there, with an exception for new features

**discarded**: This seems like a workaround. The list of features already says what is in the app

#### It asks the features what they offer

**holds**

#### Each feature needs a scenario that opens it from the menu

The one test does not miss what nobody offers.

### The ten get a fixed example menu

**discarded**: The words stay, but what they check changes out of sight. And every rebuilt entry needs another stand-in

### Rebuild the menu first, so that it knows no entry itself

**postponed**: It comes with the rebuild of the menu anyway

### The ten check only what their title says

**holds**: One behaviour per scenario. When more entries come, nobody has to touch them again

#### Some faults nobody finds then

For example an entry that is missing only when I open the menu out of a title.

# I switch to another app with a half-typed mark. Does it become a tag?

## It stays as text

Switching to another app is not a decision to create a new tag.

**postponed**: Until tags are built

### If building and maintaining that is out of proportion, the tag is just an annoyance

# How do messages get IDs without touching the old features?

## Leave the older messages, they are outside of the code we touch

**holds**

### Change all six messages at once

**discarded**: Capture, move, import and the copied log are rebuilt later

### A translator from the older messages to the new way

**discarded**: A second list of the same four, and a part of the app that would exist only for the tests

### Two ways to find a text, until the last older message is rebuilt

The price for leaving them alone.

**holds**

## The IDs keep today's words

**holds**

### `export.saved`, like the names of the commands

**discarded**: Accepted tests read today's words in the log, and the older messages could not follow

## "Open the report" waits until Import is rebuilt

**postponed**: The message does not say which report. Import itself would have to change for it

# Deletion? User Data? Git repo?

## What happens to a thought I delete?

### It only gets a mark and is kept

The mark was called a tombstone. Source: ADR-005

**discarded**: There is no deleted state any more, only live and archived

because of → Every change is a new event that stays

replaced by → Thoughts are archived, nothing is deleted

#### If another device changed it meanwhile, I have to choose

Keep it deleted, or restore it with the changes.

**discarded**: Archiving no longer makes a conflict

replaced by → Changes from other devices go in quietly, it stays archived

### Thoughts are archived, nothing is deleted

Out of sight, but restorable. Source: ADR-091

**holds**: The events are kept for good anyway

#### Archiving asks nothing, one Undo brings it all back

Also with everything inside. Source: D-99

**holds**: One Undo brings it all back, so there is nothing to ask

because of → We only ask where there's no way back

#### The whole branch goes with it and comes back with it

What I had archived earlier stays archived.

**holds**

#### Changes from other devices go in quietly, it stays archived

I see them when I restore it.

**holds**: One rule for thoughts and trees

#### To keep one thought of it: restore, move, archive again

**holds**: It happens rarely, and there is a way, just a longer one

##### If it becomes a need, we can change it easily

That was the turning point.

#### Its icon is a file cabinet, not a bin

Source: D-195

**holds**: A bin reads as deleting, and archiving loses nothing

#### The log can archive, but there is no button for it yet

**open**: The sketches and Undo come first

#### Thoughts are there to stay

**holds**: They are part of the outcome: I can look it up again if I've forgotten about it

#### Archiving can carry a why, like a commit message

The why can be left empty.

**open**: The decision record is still to come

## Why is the log never changed?

### Every change is a new event that stays

The tree is worked out from the events. Source: ADR-002

**holds**: Works offline, and small changes merge easily

led to → How can text go when the log never changes?

### May old events be tidied away one day?

Devices that were offline must still be able to merge.

**open**

### Undo is a revert, like in git

It writes a new change that brings back the old state. Source: D-25, ADR-059

**holds**: Every change is a commit that is never erased

because of → Every change is a new event that stays

#### Quick undo takes back only my own steps on this device

**holds**: With sync, someone else's change can arrive between my slip and the undo

#### The app keeps a list of my steps to undo

**discarded**: Undo has to survive closing the app

replaced by → The log itself says what I can undo

#### The log itself says what I can undo

Source: D-27

**holds**: So undo survives closing the app

#### If someone changed it since, undo stops

It names the later change and offers the history. Source: D-28

**holds**: Undo must not overwrite someone else's change

#### Only erasing can't be undone

**holds**

because of → What is erased never comes back

## What if others have the tree too?

### A shared tree can't be taken back

Source: ADR-012

**holds**: Whoever received the tree's key keeps access. A key for each person would be a much larger design

led to → What happens when someone leaves the tree?

### What happens when someone leaves the tree?

Neither a person nor a device can be removed from a tree yet.

**postponed**

#### The others start a new tree and take the content along

Source: bet card of ADR-012

**open**: The only way for now to keep new thoughts from someone

#### I mute someone on my device only

Then we see different trees.

**open**

#### The whole tree ignores someone from now on

Two people could block each other.

**open**

### When does the server delete what it holds?

For example after a tree is deleted or moves to another server. Source: "Account deletion and retention"

**open**

### Names of people and devices can be erased too

The ids stay. Source: ADR-091

**postponed**: How a name is erased waits for the decision on who someone is

because of → Who may erase what others wrote?

### Every device signs what it writes

The decision record is still to come. Source: "Identity and signed events"

**holds**: So no changed app can write in someone else's name

#### The signature covers only the structure, the text has its own

**holds**: Otherwise erasing a text would break the signature

because of → A second action erases the text for good

### Who may erase what others wrote?

**postponed**: It depends on who someone is, and that needs a decision of its own

## May something really go for good?

### When may the pictures of a deleted thought go?

**open**

### A second action erases the text for good

Only the structure of the tree stays. Source: ADR-091

**holds**: The right to have text gone, without changing a stored event

#### It can't reach devices that stay offline or files exported earlier

The app says so.

**holds**

#### The final one is called erase, the everyday one archive

"Delete" is used for neither.

**holds**: After the "right to erasure" in the GDPR

#### All or nothing: the whole branch, older versions too

**holds**

because of → Deleting user data has to be for real

##### For real means everything

If the text survives in an older version, it is not erased.

**holds**

##### Nobody can make a mistake

With levels, I would have to understand what each one leaves behind.

**holds**

##### One action, one rule

**holds**

#### Only what is archived can be erased

**holds**: So the everyday action and the final one stay apart

because of → Thoughts are archived, nothing is deleted

#### What is erased never comes back

Text that arrives later is turned away and listed, without its words.

**holds**

### How can text go when the log never changes?

answered by → The text lives beside the events, not in them

#### The text lives beside the events, not in them

The events keep ids, times and structure. The pattern is called forgettable payloads.

**holds**: The measurement stayed within the rule

because of → On the phone the tree opens about 2 % slower

##### Does the app stay fast enough?

Rule set before measuring: up to about 10 to 20 % slower on the phone is fine.

answered by → On the phone the tree opens about 2 % slower

###### On the phone the tree opens about 2 % slower

100,000 events. On the tablet it was 11 %. Source: spike 2 report

###### And in Safari?

**open**: To be measured before release 1 fixes how things are stored

##### Stored together with the events

**discarded**: Erasing takes about twice as long on the phone

replaced by → Stored in blocks of its own

##### Stored in blocks of its own

**holds**: Erasing then leaves the events' blocks alone

#### Encrypt the text and throw away the key

The pattern is called crypto-shredding.

**discarded**: Then the data is only locked, not gone

replaced by → The text lives beside the events, not in them

##### The data is still there

##### It takes up space, and time when reading and transmitting

##### Encryption can be reversed, given enough resources and time

### Deleting user data has to be for real

In the documents since 27 November, but only as the reason for a name. Source: GDPR, Art. 17, "right to erasure"

**holds**: The rights people in the EU have over their data

led to → A second action erases the text for good

led to → The text lives beside the events, not in them

### We only ask where there's no way back

**holds**

## How do I get things off this device?

### Remove a tree from this device

It stays on my other devices, archived or not. Source: D-119, ADR-091

**holds**

#### Only the tutorial can be deleted

**discarded**: It is only removed from this device, and the app says so

replaced by → Remove a tree from this device

### Remove everything from this device

It names every tree that goes, offers a copy first, and then starts like the first time. Source: D-189

**holds**

#### It asks first, like the few others that can't be undone

**holds**: It can't be undone

because of → We only ask where there's no way back

### No such button, I clear the website data in the browser

**discarded**

replaced by → Remove everything from this device

### Such a button only in test versions

**discarded**

replaced by → Remove everything from this device

### Whoever uses this browser next can open my trees

Only removing everything leaves nothing behind.

**open**

## And a whole tree?

### A tree can be archived too, on all its devices

Archived trees get a page of their own. Source: ADR-091

**holds**

### An archived tree can still be read

**discarded**: An archived tree is not opened. To read it, I restore it first

replaced by → An archived tree offers only restore and erase

### An archived tree offers only restore and erase

**holds**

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
