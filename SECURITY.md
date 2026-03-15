# Security Policy

## Reporting a Vulnerability

If you discover a security issue in K-Lite, please report it by [opening a GitHub issue](https://github.com/chrisn-au/klite/issues/new) with the label **security**.

If the issue is sensitive (e.g., could be exploited before a fix is available), email **cneave@gmail.com** instead.

## Scope

K-Lite captures screen content and places text on the system clipboard. Both of these operations handle potentially sensitive data (passwords visible on screen, confidential documents, etc.). Security issues in these areas are taken seriously.

## Design Principles

- **No network access** — K-Lite makes zero outbound connections. All processing is local.
- **No telemetry** — no analytics, crash reporting, or usage tracking.
- **No elevation required** — runs as a standard user process.
- **Minimal persistence** — settings stored in `%APPDATA%\KLite\settings.json` (user-level only). Optional startup via `HKCU` registry (user-level only).
- **Clipboard auto-clear** — optional setting to automatically clear the clipboard after a configurable timeout, preventing sensitive OCR text from lingering.
