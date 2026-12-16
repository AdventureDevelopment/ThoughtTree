const plain = `Packing for the weekend

| Item | Who | Done |
| --- | --- | --- |
| Tent | Anna | yes |
| Stove | Ben | no |
| Maps | Anna | no |

Tap a cell, then tap the line above.
`;

const formatted = `Reading list

| Book | Note | Where |
| :--- | :---: | ---: |
| **Deep Work** | read \`chapter 2\` first | [library](https://example.org/library) |
| *Range* | ~~skip~~ keep | shelf |
| Make It Stick | about \`retrieval\` | [shop](https://example.org/shop) |

Links and formatting in cells look formatted, but a tap only puts the caret there.
`;

const wide = `Trip costs, too wide for the phone

| Day | Place | Transport | Night | Food | Tickets | Notes for the group |
| --- | --- | --- | --- | --- | --- | --- |
| Friday | Bern to Interlaken | train, half fare card, two changes | hostel near the station | 45 | none | bring the long charging cable and a snack for the train |
| Saturday | Grindelwald | bus and cable car | same hostel | 60 | First cable car, 64 each | start early, the clouds come in after noon |
| Sunday | back home | train | — | 30 | none | — |
`;

const rightToLeft = `جدول عربي

| الاسم | المدينة | العمر |
| --- | --- | --- |
| سارة | القاهرة | ٣٢ |
| عمر | بيروت | ٢٨ |

טבלה בעברית

| שם | עיר |
| --- | --- |
| דנה | חיפה |
| יואב | תל אביב |
`;

const malformed = `Tables that are not quite tables

No delimiter line:

| Name | Age |
| Anna | 30 |

Delimiter with fewer columns than the header:

| Name | Age | City |
| --- | --- |
| Anna | 30 | Bern |

Rows with missing and extra cells (this one is a table):

| Name | Age |
| --- | --- |
| Anna |
| Ben | 41 | extra |

Escaped pipe in a cell:

| Command | Meaning |
| --- | --- |
| \`a \\| b\` | pipe inside code |

No outer pipes:

Name | Age
--- | ---
Anna | 30
`;

function longNote(tables) {
  const parts = ["A long note with many tables", ""];
  for (let number = 1; number <= tables; number++) {
    parts.push(`Week ${number}: what went well and what did not, written after the Friday review.`, "");
    parts.push("| Day | Task | Hours | Done |", "| --- | --- | ---: | :---: |");
    for (const day of ["Mon", "Tue", "Wed", "Thu", "Fri"]) {
      parts.push(`| ${day} | **task** ${number} with a [link](https://example.org/${number}) | ${(number % 7) + 1} | ${number % 2 ? "yes" : "no"} |`);
    }
    parts.push("");
  }
  return parts.join("\n");
}

export const samples = [
  { key: "plain", label: "Plain table", text: plain },
  { key: "formatted", label: "Bold, code and a link in cells", text: formatted },
  { key: "wide", label: "Wide table", text: wide },
  { key: "rtl", label: "Right to left", text: rightToLeft },
  { key: "malformed", label: "Malformed tables", text: malformed },
  { key: "long", label: "Long note, 80 tables", text: longNote(80) },
];
