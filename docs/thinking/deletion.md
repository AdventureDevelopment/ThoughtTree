---
thoughttree-document: 1
---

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
