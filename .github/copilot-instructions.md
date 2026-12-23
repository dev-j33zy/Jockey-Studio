# Repository-wide Copilot instructions

`UX_AUDIT.md` is the mandatory UX acceptance standard for every Jockey Studio change. Before changing app behavior or UI, review the applicable audit findings and checklist. All future updates must preserve resolved UX improvements and must not regress the audit's requirements.

For changes that affect users:

- Apply the relevant `UX_AUDIT.md` criteria during design, implementation, and verification.
- Ensure controls are discoverable, keyboard-operable, visibly focused, and programmatically named where appropriate.
- Verify contrast in both themes and communicate progress, success, and failure clearly.
- Verify settings through their actual user-facing behavior; persistence alone is not proof that a setting works.
- Update `UX_AUDIT.md` when a finding is resolved or new UX risk is identified.

Do not treat this policy as optional guidance or defer a directly affected audit requirement without explicitly recording the limitation and rationale.
