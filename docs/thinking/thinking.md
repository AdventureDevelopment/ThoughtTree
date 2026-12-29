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

### Where does this file live?

#### In a private repository

**discarded**: It belongs to ThoughtTree and demonstrates eat your own dog food

#### In the public repository of ThoughtTree

**holds**: It belongs to ThoughtTree and demonstrates eat your own dog food

##### Anything that doesn't belong to ThoughtTree stays out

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
