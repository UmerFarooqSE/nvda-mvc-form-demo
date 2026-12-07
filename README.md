# NVDA MVC Form Demo

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

The same ASP.NET Core MVC contact form, built two ways, and tested with the NVDA screen reader.

1. **Before:** placeholders only, errors shown only as a red border, a `div` styled as a button, and no focus handling after a failed submit.
2. **After:** visible labels, error text linked with `aria-describedby`, `aria-invalid` on fields with errors, a real `button`, and focus moved to the first error.

Both pages use the same model and the same server-side validation. Only the markup is different.

## What Is NVDA?

A screen reader reads the screen out loud. People who are blind or have low vision use one to hear what is on a page and to move around it with the keyboard.

[NVDA](https://www.nvaccess.org/) (NonVisual Desktop Access) is a free, open-source screen reader for Windows, made by NV Access.

## What You Need

1. [.NET 10 SDK](https://dotnet.microsoft.com/download)
2. [NVDA](https://www.nvaccess.org/download/) on Windows. A portable copy is enough.
3. A browser. I tested with Google Chrome in a Guest window, so no extensions changed the results.

## How to Run

```bash
git clone https://github.com/UmerFarooqSE/nvda-mvc-form-demo.git
cd nvda-mvc-form-demo
dotnet run
```

Open the address shown in the terminal. The home page links to both forms.

## How to Test

1. Start NVDA and turn on the Speech Viewer (NVDA menu, Tools, Speech Viewer). It shows everything NVDA says as text.
2. Open the Before page. Tab through the fields, then submit with both fields empty.
3. Listen to what NVDA says after the page reloads, then Tab between the fields.
4. Repeat on the After page and compare.

Tip: after a failed submit on the After page, focus moves into a text field and NVDA switches to focus mode. Press NVDA+Space to switch back to browse mode before reading the whole page.

## Results

Tested with NVDA 2026.3.2 and Google Chrome 158 on Windows.

| Test | Before | After |
|---|---|---|
| 1. Field names | "Full name edit" (from the placeholder) | "Full name edit" (from the label) |
| 2. Errors when reading the page | No mention of errors | "invalid entry, Enter your full name." |
| 3. Error when focus lands on a field | "Full name edit blank" | "Full name edit invalid entry Enter your full name. blank" |
| 4. Submit control | "no next button" | "Submit button" |
| 5. Focus after a failed submit | Back to the page title | Moves to the first field with an error |

## Honest Notes

1. NVDA read the placeholder-only fields with a name. That does not make placeholders a replacement for labels. A sighted user loses the hint as soon as they type.
2. One screen reader and one browser were tested. JAWS, Narrator and VoiceOver may behave differently.
3. Validation is server-side only. No client-side validation scripts are loaded, so both pages go through the same server round trip.
4. The form has two fields and no error summary. A longer form usually needs one.
5. Browser extensions can change what NVDA reads. Test in a clean browser profile.

## License

This project is licensed under the [MIT License](LICENSE).
