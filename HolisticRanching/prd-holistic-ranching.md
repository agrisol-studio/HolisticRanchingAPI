# Holistic Ranching – Product Requirements Document (PRD)

## 1. Overview

Holistic Ranching is a platform for holistic cattle management focused on tracking cattle genealogy, fertility, and health over time. The product consists of:
- A mobile Android app (with offline-first capabilities) used primarily in the field.
- A web application used for advanced data management, analysis, and reporting.

Primary value:
- Give farmers clear visibility into each animal’s lineage, mating history, offspring count, and notes (including photos) in order to improve herd fertility, genetics, and overall health.


## 2. Goals

### 2.1 Goals
- Provide a clear, visual genealogy/family tree per animal.
- Track mating seasons, partners, and outcomes (pregnancies, births, offspring count, losses).
- Enable photo and note capture per animal, including in low-connectivity environments.
- Synchronize offline mobile data reliably with the central web platform.
- Provide flexible reports around fertility, reproduction history, and herd performance.


## 3. User & Persona

There will be a single primary user of the system.

1. **Farmer / Ranch Owner-Operator**
  - Needs: Overview of herd performance, fertility trends, and individual animal history.
  - Needs: Quickly capture data (events, notes, photos) while working with animals in the field, often offline.
  - Devices: Android mobile app in the field; web app (desktop/laptop) for management and reporting.


## 4. Scope & High-Level Features

### 4.1 In Scope (MVP)
- Android mobile app (offline-first, sync to backend).
- Web application for data management and reporting.
- Animal master data model & search.
- Genealogy / family tree per animal.
- Mating season & reproduction tracking per animal.
- Per-animal notes (with photos, date, text).
- Photo capture and storage linked to animals and notes.
- Basic reporting and export (e.g., CSV/PDF or on-screen views).

## 5. Functional Requirements

### 5.1 Animal Management

**FR-1**: Create / Edit / View Animal Profiles
- Fields (initial set):
  - System-generated unique identifier.
  - Tag number (can be auto-generated and later edited).
  - Birth date.
  - Mating season (current or relevant season reference).
  - Age (can be derived from birth date, but visible on profile).
  - Sex.
  - Mother.
  - Father.
  - Owner.
  - Color.
  - Breed mix.
  - Status (alive, sold, deceased, slaughtered, etc.).
  - Termination date (if applicable).
  - Photo (primary profile photo).
  - Slaughter ready (e.g., target of 36 months).
  - Slaughter date (if applicable).
  - Live weight (at slaughter).
  - Grade (at slaughter).
  - Carcass weight (e.g., slaughter weight minus 3%).
  - Weaning ready (yes/no or status).
  - Weaning date (if applicable).
- Mobile: Create & edit profiles offline, queue sync.
- Web: Full CRUD with validation and bulk editing options (post-MVP if needed).

**FR-1a**: Buy / Add New Animals to Herd
- The user can add new animals to the herd via a **Buy** flow (for animals not born on the farm):
  - Start from a "Buy" or "Add Animal" action.
  - Capture at minimum:
    - Tag number (required; can be manually entered or follow a farm convention).
    - Sex.
    - Birth date (or approximate age).
    - Color.
    - Breed mix.
    - Status (default to alive).
  - Optionally capture:
    - Source/previous owner.
    - Purchase date.
    - Purchase notes (free text).
- Bought animals become regular animals in the herd and can participate in mating seasons, births, and reporting like any other animal.

**FR-2**: Animal Search & Filtering
- Search by tag and filters (sex, status, breed).
- Mobile: lightweight search for local/offline data.
- Web: advanced filters and sorting.


### 5.2 Genealogy & Family Tree

**FR-3**: Parent-Offspring Relationships
- Link each animal to:
  - Sire (father) – optional.
  - Dam (mother) – optional.
- Allow linking existing animals, or creating a external animal (one that is not part of the heard) during linkage.

**FR-4**: Genealogy View
- Visual family tree for a given animal:
  - Ancestors (upstream) – sire/dam, grandparents, etc. (depth TBD, e.g., 3–5 generations).
  - Descendants (downstream) – offspring and their offspring.
- Web: interactive tree (click to open animal profile).
- Mobile: simplified tree or lineage list view that is performant offline.


### 5.3 Mating Seasons & Reproduction Tracking

**FR-5**: Mating Season Entity
- Mating seasons are created once and animals are linked to a shared season (there is not a separate season per animal).
- For each mating season, store:
  - Season name/label (e.g., "2025 Spring Season").
  - Start date & end date.

**FR-5a**: Animals in a Mating Season
- Link multiple animals (cows/heifers and bulls) to a mating season.
- For each animal in a season, store:
  - Animal reference.
  - Role (e.g., breeding cow, bull).
  - Reproductive status for that season (e.g., pending, pregnant, not pregnant, unknown).

**FR-6**: Birth & Offspring Tracking
- From a pregnant cow in a mating season, the user can start a **Birth** action.
- For each birth event:
  - Select the pregnant cow (mother) and mating season.
  - Enter the number of offspring (single, twins, etc.).
  - For each offspring, capture details:
    - Auto-generated tag number (editable, see rules below).
    - Sex.
    - Color (optional).
    - Birth date (default to selected birth date).
    - Status at birth (alive, stillborn, etc.).
  - Link the birth to the mother and father (if known).
  - Create offspring animal profiles directly from the birth record.

**FR-6a**: Auto-Generation of Offspring Tag Numbers
- When creating offspring from a birth event:
  - Default tag numbers are auto-generated using:
    - The last two digits of the mating season year (e.g., `25` for 2025 season).
    - followed by a dash `-`
    - Followed by a three-digit sequential number per mating season (e.g., `001`, `002`, ...).
  - The sequence is maintained per mating season and increments with each new offspring created in that season.
  - The user can manually override the auto-generated tag number for any offspring before saving.

**FR-7**: Fertility Metrics per Animal
- Derived metrics (computed on web, read-only on mobile):
  - Number of mating seasons participated in.
  - Number of confirmed pregnancies.
  - Number of births.
  - Total offspring count.
  - Calf survival rate (optional for MVP).


### 5.4 Notes & Photos per Animal

**FR-9**: Per-Animal Notes
- For each animal, users can create notes with:
  - Date (when the note is relevant; default: current date, editable).
  - Text (note content, required).
  - Photo(s) related to the note (optional but supported).
  - Tag (a label/keyword to categorize the note).
- Notes are listed chronologically per animal.

**FR-10**: Attach Photos to Notes and/or Animal
- From mobile:
  - Capture photo via camera or select from gallery.
  - Attach one or multiple photos to a note.
- From web:
  - Upload images from desktop.
- Photos are stored and linked to the specific animal, and optionally to a note.

**FR-11**: Offline Storage of Notes & Photos (Mobile)
- Notes and associated photos created offline are stored locally.
- Sync queue should handle:
  - Large image uploads.
  - Partial syncs with retries.


### 5.5 Reporting & Analytics

**FR-12**: Fertility & Reproduction Reports (Web)
- Reports by animal and herd level (examples):
  - Offspring count per animal over a period.
  - Mating seasons and outcomes per animal.
  - Animals with low fertility indicators (e.g., many matings, few births).
- Basic export (CSV or PDF, TBD) for selected reports.

**FR-13**: Animal Summary View
- For each animal, provide a consolidated overview:
  - Profile data.
  - Genealogy summary.
  - Mating seasons and offspring counts.
  - Recent notes and photos.


## 6. Platform Requirements

### 6.1 Mobile Android App

**FR-14**: Offline-First Data Model
- Local data store for:
  - Animals.
  - Mating seasons.
  - Notes & photos.
- App must be usable with zero connectivity (view existing locally cached data, create new records, edit queued items).

**FR-15**: Sync Engine
- Sync direction: mobile ↔ backend (used by web app).
- Behaviors:
  - Automatic sync when connectivity is detected (Wi-Fi and/or data) and user-configurable controls (e.g., "sync on Wi-Fi only").
  - Conflict resolution strategy (e.g., last-write-wins for MVP, with server time authority).
  - Clear sync status indicators (e.g., unsynced changes, last sync time).

**FR-16**: Access Control (Mobile)
- Single-user setup. Optionally protect access with a simple PIN/password or device-level security.

**FR-17**: Basic UX Requirements
- Fast animal lookup (local search on device).
- Easy flow to:
  - Find animal → open profile → add note → add photos.
  - Start/edit a mating season and events.


### 6.2 Web Application

**FR-18**: Data Management
- Full CRUD for animals, mating seasons, notes, and photos (view only for raw images; upload allowed).
 - Manage reference lists for breeds, tags, and owners on the web app (each item has a name only).
- Bulk operations (optional post-MVP): import animals via CSV.

**FR-19**: Advanced Views
- Genealogy tree visualization.
- Tabular lists with filters and sorting.

**FR-20**: Reporting UI
- List of available reports.
- Parameter selection (date ranges, filters by herd, sex, status).
- Display reports in tables/charts (charting can be iterative).

**FR-21**: Access Control (Web)
- Single-user access to the web app. No multi-user management or roles required for MVP.


## 7. Non-Functional Requirements

**NFR-1**: Performance
- Mobile: Key screens (animal list, animal detail) load in < 2 seconds from local storage.
- Web: Lists and detail pages load in < 3 seconds for typical datasets (< 10,000 animals).

**NFR-2**: Reliability
- Sync mechanism must ensure no silent data loss.
- Logging and monitoring on backend for sync failures and errors.

**NFR-3**: Security & Privacy
- Animal data may be sensitive for the farmer (but typically non-personal); still, follow reasonable security practices:
  - All network communication over HTTPS.
  - Proper authentication and authorization.

**NFR-4**: Usability
- Interfaces should be usable with minimal training.
- Support local naming and terminology (future localization support).

**NFR-5**: Scalability
- System should support thousands of animals for a single farm.


## 8. Open Questions & Assumptions

**OQ-1**: Identification
- Do we need official registry IDs or just local farm IDs?

**OQ-2**: Media Storage
- Storage backend for photos (e.g., cloud object storage) and retention policies.

**OQ-3**: Reporting Detail
- Which initial reports are must-have for MVP vs. later iterations?
*** End Patch


## 9. Versioning

- **Version**: v0.1 (Initial draft)
- **App Name**: "Holistic Ranching" (note: spelling to be confirmed vs. "Hollistic Ranching").
- Updates to this PRD should be captured in this file with revision history.
