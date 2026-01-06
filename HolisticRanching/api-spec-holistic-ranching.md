# Holistic Ranching – API Specification (Draft)

This document defines a draft HTTP/JSON API for the Holistic Ranching backend.
It is intended as a starting point for implementation; details may evolve during development.

---

## 1. General

- **Base URL (example)**: `https://api.holistic-ranching.example.com/v1`
- **Protocol**: HTTPS only
- **Format**: JSON request/response bodies
- **Authentication**: Simple token-based (single user for now)
  - Client sends header: `Authorization: Bearer <token>`
- **Errors**: JSON error object with HTTP status codes

### 1.1 Error Response Format

```json
{
  "error": {
    "code": "string",         // e.g. "not_found", "validation_error"
    "message": "string",      // human-readable summary
    "details": {               // optional field-specific issues
      "fieldName": ["msg1", "msg2"]
    }
  }
}
```

---

## 2. Authentication

> There is only one user for now, but the API is designed to support token-based access.

### 2.1 POST /auth/login

- **Description**: Exchange credentials for an access token.
- **Request body** (example):

```json
{
  "username": "string",
  "password": "string"
}
```

- **Response 200**:

```json
{
  "token": "jwt-or-random-token-string",
  "expiresAt": "2025-01-31T12:00:00Z"
}
```

### 2.2 POST /auth/logout

- **Description**: Invalidate the current access token (optional for MVP).
- **Headers**: `Authorization: Bearer <token>`
- **Request body**: _empty_
- **Response 204**: No content

---

## 3. Core Data Types (Simplified)

These are conceptual shapes; implementation can extend them.

### 3.1 Animal

```json
{
  "id": "string",                 // system-generated unique identifier
  "tagNumber": "string",          // may be auto-generated or manually set
  "birthDate": "YYYY-MM-DD" | null,
  "matingSeasonId": "string" | null, // current or relevant season
  "age": {
    "years": 2,
    "months": 3
  },
  "sex": "male" | "female" | "unknown",
  "motherId": "string" | null,
  "fatherId": "string" | null,
  "ownerId": "string" | null,
  "color": "string" | null,
  "breedMix": "string" | null,
  "status": "alive" | "sold" | "deceased" | "slaughtered",
  "terminationDate": "YYYY-MM-DD" | null,
  "photoUrl": "string" | null,
  "slaughterReady": true,
  "slaughterDate": "YYYY-MM-DD" | null,
  "liveWeightKg": 550.0,
  "grade": "string" | null,
  "carcassWeightKg": 350.0,
  "weaningReady": true | false | null,
  "weaningDate": "YYYY-MM-DD" | null,
  "createdAt": "2025-01-01T10:00:00Z",
  "updatedAt": "2025-01-02T09:00:00Z"
}
```

### 3.2 Mating Season

```json
{
  "id": "string",
  "name": "2025 Spring Season",
  "year": 2025,
  "startDate": "YYYY-MM-DD",
  "endDate": "YYYY-MM-DD" | null,
  "location": "string" | null,
  "createdAt": "2025-01-01T10:00:00Z",
  "updatedAt": "2025-01-02T09:00:00Z"
}
```

### 3.3 Animal-in-Season (Participation)

```json
{
  "id": "string",               // participation id
  "seasonId": "string",
  "animalId": "string",
  "role": "cow" | "heifer" | "bull",
  "reproductiveStatus": "pending" | "pregnant" | "not_pregnant" | "unknown",
  "createdAt": "2025-01-01T10:00:00Z",
  "updatedAt": "2025-01-02T09:00:00Z"
}
```

### 3.4 Birth

```json
{
  "id": "string",
  "seasonId": "string",
  "motherId": "string",
  "fatherId": "string" | null,
  "birthDate": "YYYY-MM-DD",
  "numberOfOffspring": 2,
  "offspring": [
    {
      "animalId": "string",          // newly created animal id
      "tagNumber": "string",         // auto-generated, editable
      "sex": "male" | "female" | "unknown",
      "color": "string" | null,
      "statusAtBirth": "alive" | "stillborn" | "died_later",
      "carcassWeightKg": null         // optional
    }
  ],
  "createdAt": "2025-01-01T10:00:00Z",
  "updatedAt": "2025-01-02T09:00:00Z"
}
```

### 3.5 Note

```json
{
  "id": "string",
  "animalId": "string",
  "date": "YYYY-MM-DD",
  "text": "string",
  "photoUrls": ["string"],
  "tagId": "string" | null,
  "createdAt": "2025-01-01T10:00:00Z",
  "updatedAt": "2025-01-02T09:00:00Z"
}
```

### 3.6 Reference Types

- **Breed**: `{ "id": "string", "name": "string" }`
- **Owner**: `{ "id": "string", "name": "string" }`
- **NoteTag**: `{ "id": "string", "name": "string" }`

---

## 4. Animals

### 4.1 GET /animals

- **Description**: List animals with optional filters.
- **Query parameters** (optional):
  - `tagNumber=` – exact or partial match
  - `sex=` – `male` | `female` | `unknown`
  - `status=` – `alive` | `sold` | `deceased` | `slaughtered`
  - `breed=` – free-text filter (implementation-specific)
  - `updatedSince=` – ISO timestamp for sync (optional)
  - `page=` / `pageSize=` – pagination
- **Response 200**:

```json
{
  "items": [ { "id": "..." } ],
  "page": 1,
  "pageSize": 50,
  "total": 123
}
```

### 4.2 POST /animals (Buy / Add)

- **Description**: Create a new animal in the herd (e.g., bought animal).
- **Request body** (simplified):

```json
{
  "tagNumber": "string",         
  "sex": "male" | "female" | "unknown",
  "birthDate": "YYYY-MM-DD" | null,
  "approximateAgeMonths": 18,     // optional alternative to birthDate
  "color": "string" | null,
  "breedMix": "string" | null,
  "status": "alive",
  "ownerId": "string" | null,
  "sourceOwnerId": "string" | null,   // previous owner if tracked
  "purchaseDate": "YYYY-MM-DD" | null,
  "purchaseNotes": "string" | null
}
```

- **Response 201**: Full `Animal` object.

### 4.3 GET /animals/{id}

- **Description**: Get full details for a single animal.
- **Response 200**: `Animal`.

### 4.4 PATCH /animals/{id}

- **Description**: Partially update an animal (e.g., status, weights, photos).
- **Request body**: Any subset of `Animal` fields (except `id`).
- **Response 200**: Updated `Animal`.

### 4.5 DELETE /animals/{id}

- **Description**: Soft-delete or archive an animal (implementation-specific). Often not used.
- **Response 204**.

---

## 5. Mating Seasons

### 5.1 GET /mating-seasons

- **Description**: List mating seasons.
- **Query parameters**:
  - `year=` – filter by calendar year
- **Response 200**: Array of `MatingSeason`.

### 5.2 POST /mating-seasons

- **Description**: Create a new mating season.
- **Request body**:

```json
{
  "name": "2025 Spring Season",
  "year": 2025,
  "startDate": "YYYY-MM-DD",
  "endDate": "YYYY-MM-DD" | null,
  "location": "string" | null
}
```

- **Response 201**: `MatingSeason`.

### 5.3 GET /mating-seasons/{id}

- **Description**: Get full details for a mating season.
- **Response 200**: `MatingSeason`.

### 5.4 PATCH /mating-seasons/{id}

- **Description**: Update season metadata.
- **Response 200**: Updated `MatingSeason`.

### 5.5 DELETE /mating-seasons/{id}

- **Description**: Delete/close a mating season (implementation-specific).
- **Response 204**.

---

## 6. Animals in a Mating Season

### 6.1 GET /mating-seasons/{seasonId}/animals

- **Description**: List all animal participations for a season.
- **Response 200**: Array of `Animal-in-Season` objects.

### 6.2 POST /mating-seasons/{seasonId}/animals

- **Description**: Add animals to a mating season.
- **Request body**:

```json
{
  "animalId": "string",
  "role": "cow" | "heifer" | "bull",
  "reproductiveStatus": "pending" | "pregnant" | "not_pregnant" | "unknown"
}
```

- **Response 201**: `Animal-in-Season`.

### 6.3 PATCH /mating-seasons/{seasonId}/animals/{participationId}

- **Description**: Update the role or reproductive status for a specific animal in a season (e.g., mark as pregnant).
- **Request body**:

```json
{
  "role": "cow" | "heifer" | "bull",
  "reproductiveStatus": "pending" | "pregnant" | "not_pregnant" | "unknown"
}
```

- **Response 200**: Updated `Animal-in-Season`.

### 6.4 DELETE /mating-seasons/{seasonId}/animals/{participationId}

- **Description**: Remove an animal from a season (if added by mistake, etc.).
- **Response 204**.

---

## 7. Births

### 7.1 POST /births

- **Description**: Record a birth event for a pregnant cow in a given mating season and create offspring animals.
- **Request body**:

```json
{
  "seasonId": "string",
  "motherId": "string",
  "fatherId": "string" | null,
  "birthDate": "YYYY-MM-DD",
  "numberOfOffspring": 2,
  "offspring": [
    {
      "tagNumber": "string" | null,   // if null, auto-generate per rules
      "sex": "male" | "female" | "unknown",
      "color": "string" | null,
      "statusAtBirth": "alive" | "stillborn" | "died_later"
    }
  ]
}
```

- **Auto tag-number rules** (from PRD):
  - If `tagNumber` is not provided for an offspring:
    - Use the last two digits of the `year` of the mating season (e.g., `25` for 2025).
    - Append a three-digit sequential number per season (e.g., `001`, `002`, ...), possibly with a dash (`25-001`).
  - The API returns the final tag numbers in the response.

- **Response 201**:

```json
{
  "birth": { /* Birth object */ },
  "offspring": [
    {
      "animal": { /* full Animal object */ },
      "statusAtBirth": "alive"
    }
  ]
}
```

### 7.2 GET /births

- **Description**: List birth events, optionally filtered by season or mother.
- **Query parameters**:
  - `seasonId=`
  - `motherId=`
  - `updatedSince=`

- **Response 200**: Array of `Birth`.

### 7.3 GET /births/{id}

- **Description**: Get details for a specific birth.
- **Response 200**: `Birth`.

---

## 8. Notes & Photos

### 8.1 GET /animals/{animalId}/notes

- **Description**: List notes for a specific animal.
- **Query parameters**:
  - `fromDate=` / `toDate=` (optional)
- **Response 200**: Array of `Note`.

### 8.2 POST /animals/{animalId}/notes

- **Description**: Create a new note for an animal.
- **Request body**:

```json
{
  "date": "YYYY-MM-DD",          // default to today if omitted
  "text": "string",               // required
  "tagId": "string" | null,
  "photoIds": ["string"]         // IDs returned by upload endpoint
}
```

- **Response 201**: `Note`.

### 8.3 PATCH /animals/{animalId}/notes/{noteId}

- **Description**: Update an existing note (text, date, tag, photos).
- **Response 200**: Updated `Note`.

### 8.4 DELETE /animals/{animalId}/notes/{noteId}

- **Description**: Delete a note.
- **Response 204**.

### 8.5 POST /media/photos

- **Description**: Upload a photo to be associated with an animal or note.
- **Request**: `multipart/form-data` with image file.
- **Response 201**:

```json
{
  "id": "string",
  "url": "https://.../photo.jpg"
}
```

---

## 9. Reference Data (Breeds, Owners, Note Tags)

All of these are simple name-only reference tables managed via the web app.

### 9.1 Breeds

- **GET /breeds** – list all breeds.
- **POST /breeds** – create a breed.
  - Body: `{ "name": "string" }`
- **PATCH /breeds/{id}** – update name.
- **DELETE /breeds/{id}** – delete breed (if not used, or soft-delete policy).

### 9.2 Owners

- **GET /owners** – list owners.
- **POST /owners** – create owner.
  - Body: `{ "name": "string" }`
- **PATCH /owners/{id}** – update name.
- **DELETE /owners/{id}** – delete owner.

### 9.3 Note Tags

- **GET /note-tags** – list note tags.
- **POST /note-tags** – create tag.
  - Body: `{ "name": "string" }`
- **PATCH /note-tags/{id}** – update name.
- **DELETE /note-tags/{id}** – delete tag.

---

## 10. Sync Considerations (Mobile)

To support offline-first mobile usage, list endpoints should:

- Accept an optional `updatedSince` query parameter to return only records changed since a given timestamp.
- Return `createdAt` and `updatedAt` for all mutable resources.

Conflict resolution strategy (MVP):

- Client sends last-known `updatedAt` in updates (e.g., via `If-Unmodified-Since` header or field in body).
- Server can reject updates with a `409 conflict` if the record has changed since, or simply apply last-write-wins, depending on chosen approach.

This draft should be kept in sync with the latest PRD as features evolve.
