# InfraLite lab guide

Each lab lists its goal, the files it adds or changes, the ideas it teaches and a check that
proves it works. Every lab ends at the git tag of the same name.

```bash
git switch -c my-lab-03 lab-02    # start Lab 03 from the end of Lab 02
git diff lab-02 lab-03 --stat     # the files Lab 03 changes
```

Paths starting `api/` are in the .NET API; paths starting `web/` are in the React app.

---

## Lab 00 · Setup

**Goal:** Both apps run, and the React page reaches the API through the Vite proxy.

- `api/InfraLite.Api/Program.cs`: services, Swagger and the `/api/health` endpoint
- `api/InfraLite.Api/Properties/launchSettings.json`: the API port (5080)
- `web/vite.config.ts`: the `/api` proxy to port 5080
- `web/src/api/client.ts`: the one axios instance every call uses
- `web/src/App.tsx`: calls `/api/health`

**Concepts:** two processes in development, a dev proxy instead of CORS, Swagger.

**Check:** http://localhost:5173 shows **API status: ok**. Stop the API and reload: the page says
it cannot reach the API.

---

## Lab 01 · Database

**Goal:** Store the data in SQLite with EF Core, and seed lookup tables and sample data.

- `api/.../Models/`: `Classification`, `Region`, `Deo`, `Road`, `RoadSection`, `Bridge`, `GeoPoint`,
  and `AuditedEntity` (CreatedBy / CreatedDate / UpdatedBy / UpdatedDate, as in MYPS)
- `api/.../Data/InfraLiteDbContext.cs`: tables, unique indexes, foreign keys (`Restrict`), and the
  section line saved as one JSON column (`OwnsMany(...).ToJson()`)
- `api/.../Rules/GeoMath.cs`: distance between two points (haversine) and the length of a line,
  used by the sample data to work out section lengths
- `api/.../Data/SeedData.cs`: 5 Mindanao regions, 10 DEOs, 6 sample roads, 7 sections, 5 bridges
- `api/.../Controllers/LookupsController.cs`: `GET /api/lookups`
- `api/.../Program.cs`: registers the DbContext, then creates and seeds the database on start

**Concepts:** DbContext, entity configuration, relationships, `EnsureCreated`, owned types as
JSON, projecting with `Select` into DTOs.

**Check:** Swagger → `GET /api/lookups` returns 3 classifications, 5 regions and 10 DEOs. Open
`api/InfraLite.Api/infralite.db` with the *SQLite Viewer* VS Code extension and look at the
`RoadSections.Path` column.

---

## Lab 02 · Roads API

**Goal:** Full CRUD for roads with search, paging and validation.

- `api/.../Dtos/PagedResult.cs`: the page shape and `ListQuery` (`search`, `page`, `pageSize`)
- `api/.../Dtos/RoadDtos.cs`: `RoadDto` (what the API sends) and `RoadInput` (what it receives)
- `api/.../Rules/ValidationErrors.cs`: messages per field
- `api/.../Rules/RoadRules.cs`: the rules that need no database
- `api/.../Controllers/InfraControllerBase.cs`: 400 / 404 / 409 helpers and `CurrentUser`
- `api/.../Controllers/RoadsController.cs`: `GET` (search + paging), `GET {id}`, `POST`, `PUT`,
  `DELETE`, plus the rules that need the database
- `api/InfraLite.Tests/`: the xUnit project and `RoadRulesTests.cs`

| Rule | Answer |
|---|---|
| Road ID required, 3–20 characters, letters / numbers / dashes (saved in capitals) | 400 on `roadCode` |
| Road ID not used by another road | 400 on `roadCode` |
| Name required, at most 200 characters | 400 on `name` |
| Classification chosen and exists | 400 on `classificationId` |
| A road that has sections cannot be deleted | 409 |

Errors use the standard ASP.NET shape `{ "errors": { "roadCode": ["..."] } }`, which the web app
shows under each field.

**Concepts:** controllers, DTOs vs entities, validation in one place, unit-testing rules without a
database, status codes.

**Check:** `dotnet test` passes. In Swagger, create a road with Road ID `mn-r001`: 400, already
used. Delete road 1: 409. Delete road 6 (MN-R006, no sections): 204.

---

## Lab 03 · Roads screen

**Goal:** The first real screen: a searchable, paged table and an add/edit form.

- `web/src/api/types.ts`, `roads.ts`, `lookups.ts`, `errors.ts` (reads the API's error shapes)
- `web/src/hooks/usePagedList.ts`: search + paging + reload for any list
- `web/src/components/`: `Layout`, `DataTable`, `Pager`, `SearchBox` (waits for typing to
  pause), `Modal`, `Field` / `ErrorBanner`, `ConfirmDelete`
- `web/src/utils/format.ts`: dates and lengths
- `web/src/pages/infra/InfraPage.tsx` (the tabs), `RoadsTab.tsx`, `RoadForm.tsx`, `LastChange.tsx`
- `web/src/App.tsx`: routes `/infra/roads`

**Concepts:** React Router nested routes, typed API calls, a custom hook, controlled forms, showing
the server's validation messages instead of repeating the rules in the browser.

**Check:** Search "davao" shows one road. Add a road with Road ID `MN-R001`: the message appears
under Road ID. Delete MN-R001: the dialog shows "Delete its sections first".

---

## Lab 04 · Road Sections + drawing lines

**Goal:** Sections belong to a road and a DEO and have a line on the map. The API computes the
length from the line.

- `api/.../Dtos/SectionDtos.cs`, `Rules/SectionRules.cs`, `Controllers/RoadSectionsController.cs`
  (`/api/road-sections`, with a `roadId` filter)
- `api/InfraLite.Tests/GeoMathTests.cs`, `SectionRulesTests.cs`
- `web/src/utils/geo.ts`: the same length formula in TypeScript, for a live preview
- `web/src/components/map/BaseMap.tsx`: a Leaflet map with OpenStreetMap tiles. It zooms to given
  points and re-measures itself when its box changes size (otherwise a map in a dialog stays grey).
- `web/src/components/map/DrawLine.tsx` (click to add points), `SectionLines.tsx`
- `web/src/components/DeoSelect.tsx`: DEOs grouped by region
- `web/src/pages/infra/SectionsTab.tsx`, `SectionForm.tsx`

| Rule | Answer |
|---|---|
| At least 2 points, all inside the Philippines, with some length | 400 on `path` |
| Section ID unique; road and DEO exist | 400 on the field |
| A changed line must still reach the end of every bridge on the section | 400 on `path` |
| A section that has bridges cannot be deleted | 409 |

**Concepts:** Leaflet in React (`MapContainer`, `useMapEvents`, `Polyline`, `CircleMarker`),
`[lat, lng]` order, computing on the server rather than trusting the browser.

**Check:** Add a section to MN-R006 by clicking 3 points. The length in the form matches the
length in the "saved" message. Try to save with 1 point: the message appears under the map.

---

## Lab 05 · Bridges + placing points

**Goal:** Bridges belong to a section. Click near the section and the bridge snaps onto the line,
and its chainage (**From**, metres from the start of the section) is filled in for you.

- `api/.../Rules/GeoMath.cs`: `Locate`, the nearest spot on a line and how far along it is
- `api/.../Dtos/BridgeDtos.cs`, `Rules/BridgeRules.cs`, `Controllers/BridgesController.cs`
- `api/InfraLite.Tests/BridgeRulesTests.cs`, plus `Locate` tests in `GeoMathTests.cs`
- `web/src/utils/geo.ts`: `snapToPath`, the same algorithm as `Locate`
- `web/src/components/map/PickPoint.tsx` (click to choose one point), `BridgePoints.tsx`
- `web/src/pages/infra/BridgesTab.tsx`, `BridgeForm.tsx`

| Rule | Answer |
|---|---|
| From ≥ 0, Length > 0, Overall width > 0 | 400 on the field |
| From + Length ≤ the section's length | 400 on `lengthM` (or `fromM` if From is already past the end) |
| Carriageway is optional, and not wider than the overall width | 400 on `carriagewayM` |
| The point is within 50 m of the section's line | 400 on `location` |

**Concepts:** points vs lines, snapping, chainage, cross-field and cross-table rules, numbers that
may be empty (`double?`, `number | null`).

**Check:** Add a bridge on MN-R001-S01 by clicking near the line: the note says how far it
snapped and From is filled in. Change From so the bridge runs past the section's end: the API
answers 400 on Length.

---

## Lab 06 · Map + GeoJSON

**Goal:** Publish the network as GeoJSON and show all of it on one map.

- `api/.../Controllers/GeoJsonController.cs`: `GET /api/geojson`, one `FeatureCollection` with a
  `LineString` per section and a `Point` per bridge
- `web/src/api/geojson.ts`: typed features (the `geojson` types come with `@types/leaflet`)
- `web/src/pages/map/MapPage.tsx`: Leaflet's `GeoJSON` layer, coloured by classification, with a
  popup and tooltip on each feature
- `web/src/components/Layout.tsx`: the **Map** link

**Concepts:** GeoJSON coordinates are `[longitude, latitude]` (the opposite of Leaflet), feature
properties, styling by attribute, escaping text put into HTML popups.

**Check:** Open http://localhost:5080/api/geojson, copy everything and paste it into
https://geojson.io: the same lines and points appear. In the app, the Map page shows every
section and bridge; clicking one opens its details.

---

## Ideas for extra exercises

- Add a **Length** column filter: sections longer than *n* km.
- Let the user **drag** a point of a section line to move it (Leaflet `draggable` markers).
- Add a **Region** filter to the Map page, sending `?regionId=` to `/api/geojson`.
- Replace `EnsureCreated` with **EF Core migrations** (`dotnet ef migrations add Initial`).
- Show **who changed what**: an audit list from the `UpdatedBy` / `UpdatedDate` columns.
