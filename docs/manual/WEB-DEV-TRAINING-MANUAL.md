# Introduction

## About this Manual

This manual is the participant's guide to the **Web Development Training** of the Web-based Multi-Year Planning System (MYPS). The training is a two-day **code walkthrough** of InfraLite, a small application built for this course with the same technology as MYPS.

InfraLite copies the basics of the MYPS **Infrastructure Management** module, the future road network of roads, road sections and bridges, and adds a simple map. It is not the MYPS code. Its data is made-up sample data placed in Mindanao.

The source code is public:

- Repository — https://github.com/itsmeyuukii/infralite-training

- Lab guide — `docs/LABS.md` in the repository

- This manual — `docs/manual/` in the repository

## Training Objectives

By the end of the two days you can:

- Run a .NET Web API and a React web application side by side, and explain how the browser reaches the API.

- Read an Entity Framework Core model and say which tables, keys and relationships it creates.

- Follow one request from a React screen through the API to the database and back, including how a validation error reaches the right field on the form.

- Explain where business rules belong, and test them without a database.

- Draw lines and place points on a Leaflet map, and explain how a length and a chainage are worked out from map coordinates.

- Publish data as GeoJSON and read it in any GIS tool.

- Compare each part of InfraLite with the matching part of MYPS.

## Who Should Attend

| Participants | What they need beforehand |
| --- | --- |
| Selected Planning Service staff – Central Office | Basic programming in any language. Comfortable with a terminal. |
| IMS staff – Central Office | The same. Knowledge of SQL helps. |

You do not need to know C#, React or GIS beforehand. The walkthrough explains each piece as it appears.

## How the Training Works

The course is a **code walkthrough**, not a coding race. For each session the facilitator opens the code at one step of the application's history and explains it, and you follow on your own laptop with the same code running.

The application is built in seven steps, called **labs**. Each lab ends at a **git tag**: `lab-00` is the empty skeleton and `lab-06` is the finished application. Switching to a tag shows you the code exactly as it was at the end of that lab, so you are never behind.

Each session in this manual has the same parts:

- ***Follow along*** — the git tag to switch to and how to run it.

- ***Walkthrough*** — the files the facilitator opens, in order, with the important lines.

- ***Try it*** — short things to do on your own copy: call the API, break a rule, read the result.

- ***Check*** — how you know it works.

- ***Key points*** — what to remember, and how MYPS does the same thing.

## Conventions Used

- `Code`, file names and commands are in a fixed-width font.

- Paths that start with `api/` are in the .NET API. Paths that start with `web/` are in the React application. `api/.../` is short for `api/InfraLite.Api/`.

- **Bold** marks a button or link you click.

- Text in double quotes is copied exactly from the screen, e.g. "Delete its sections first".

# Training Schedule

The training runs on **Tuesday 5 and Wednesday 6 January 2027** at the DPWH Central Office, as the second training of the Web-based MYPS series.

## Day 1 – Foundations: Database, API and Screens

| Time | Session | Tag |
| --- | --- | --- |
| 08:00 – 08:30 | Registration and opening | |
| 08:30 – 09:30 | Session 1 – The Stack and the Project | `lab-00` |
| 09:30 – 09:45 | Break | |
| 09:45 – 11:00 | Session 2 – The Database | `lab-01` |
| 11:00 – 12:00 | Session 3 – The Roads API (part 1: reading data) | `lab-02` |
| 12:00 – 13:00 | Lunch | |
| 13:00 – 14:15 | Session 3 – The Roads API (part 2: rules and tests) | `lab-02` |
| 14:15 – 14:30 | Break | |
| 14:30 – 16:30 | Session 4 – The Roads Screen | `lab-03` |
| 16:30 – 17:00 | Day 1 recap and questions | |

## Day 2 – Maps and GIS

| Time | Session | Tag |
| --- | --- | --- |
| 08:00 – 08:15 | Day 1 in five minutes | |
| 08:15 – 10:00 | Session 5 – Road Sections and Drawing Lines | `lab-04` |
| 10:00 – 10:15 | Break | |
| 10:15 – 12:00 | Session 6 – Bridges and Snapping to a Line | `lab-05` |
| 12:00 – 13:00 | Lunch | |
| 13:00 – 14:15 | Session 7 – GeoJSON and the Network Map | `lab-06` |
| 14:15 – 14:30 | Break | |
| 14:30 – 15:45 | Session 8 – Guided Exercise | `main` |
| 15:45 – 16:30 | Assessment and InfraLite compared with MYPS | |
| 16:30 – 17:00 | Closing and training evaluation | |

# Before the Training

Set up your laptop before Day 1. The setup takes about 30 minutes on a good connection. The facilitator checks every laptop during registration.

## What to Install

| Tool | Version | Check it with |
| --- | --- | --- |
| .NET SDK | 8.0 or newer | `dotnet --version` |
| Node.js | 20 or newer (LTS) | `node -v` |
| Git | any recent version | `git --version` |
| Visual Studio Code | latest, with the **C# Dev Kit** extension | |
| A web browser | Chrome or Edge | |

No database server is needed. InfraLite uses SQLite, which keeps the whole database in one file that the API creates by itself.

The map tiles come from OpenStreetMap, so the training room needs internet access.

## Get the Code

Open a terminal in the folder where you keep your projects and run:

```bash
git clone https://github.com/itsmeyuukii/infralite-training.git
cd infralite-training
cd web
npm install
```

Run `npm install` on `main`, as above. It installs every package the finished application uses, so the web application also works when you switch to an earlier lab.

## Run It for the First Time

InfraLite is two programs. Run each in its own terminal.

**Terminal 1 — the API**

```bash
cd api/InfraLite.Api
dotnet run
```

The API starts on http://localhost:5080. On the first run it creates the database file `infralite.db` and fills it with the sample data.

**Terminal 2 — the web application**

```bash
cd web
npm run dev
```

Open http://localhost:5173 in the browser. The Roads list appears with six sample roads, and the header says "API connected".

![The Roads tab of Infrastructure Management with six sample roads, the search box, the Add road button and the API connected indicator in the header](images/wd-03-roads.png)

*Figure 1. InfraLite running for the first time.*

## Switching Between Labs

To look at the code as it was at the end of a lab:

```bash
git switch --detach lab-02
```

Stop the API with **Ctrl+C** before you switch, and start it again with `dotnet run` afterwards. The web application reloads by itself. To come back to the finished application, run `git switch main`.

If you change files and want to switch anyway, keep your changes on a branch of your own (`git switch -c my-notes`) or throw them away (`git restore .`).

## If Something Does Not Start

| Problem | What it means | What to do |
| --- | --- | --- |
| "Cannot reach the API. Is it running on port 5080?" | The web application is running but the API is not. | Start the API in terminal 1. |
| `dotnet` is not recognised | The .NET SDK is not installed, or the terminal was opened before it was. | Install the .NET 8 SDK and open a new terminal. |
| "Address already in use" for port 5080 or 5173 | Another copy is already running. | Close the other terminal, or end the `InfraLite.Api` or `node` process. |
| The build fails with "file is being used by another process" | The API is still running from another terminal. | Stop it with **Ctrl+C** and run `dotnet run` again. |
| The map is grey but lines and points show | No internet, so no map tiles. | Check the connection. Everything else still works. |
| The sample data looks wrong | The database was changed during an exercise. | Stop the API, delete `api/InfraLite.Api/infralite.db` and start it again. |

# Day 1 – Foundations

## Session 1 – The Stack and the Project

***Follow along***

```bash
git switch --detach lab-00
```

Run the API and the web application. The page shows "API status: ok".

***Walkthrough***

The facilitator opens the repository in VS Code and walks the two halves:

| Part | Folder | MYPS equivalent |
| --- | --- | --- |
| API | `api/InfraLite.Api` | `Main`, `WebAPI`, `DBHelper` |
| Tests | `api/InfraLite.Tests` | `MYPS.UnitTests` |
| Web application | `web` | `FE` |

`api/.../Program.cs` is where the API starts. It registers controllers and Swagger, and maps one endpoint by hand:

```csharp
// A quick "is the API up?" check. The React app calls this on its home page.
app.MapGet("/api/health", () => new { status = "ok", app = "InfraLite" });
```

`web/vite.config.ts` is the link between the two. During development the browser only talks to Vite on port 5173, and Vite forwards every `/api` request to the API on port 5080:

```ts
server: {
  port: 5173,
  proxy: {
    '/api': { target: apiUrl, changeOrigin: true },
  },
},
```

Because the browser sees one address, there is no CORS (cross-origin) setup to do. MYPS uses the same proxy in `FE/vite.config.ts`.

`web/src/api/client.ts` creates the one axios instance every screen uses, with `baseURL: '/api'`.

***Try it***

- Open http://localhost:5080/swagger. Swagger lists the API's endpoints and lets you call them. Expand `GET /api/health`, click **Try it out**, then **Execute**.

- Stop the API and reload http://localhost:5173. The page says "Cannot reach the API". Start the API again.

***Check***

Swagger answers `{"status":"ok","app":"InfraLite"}` and the web page shows "API status: ok".

***Key points***

- Two programs in development: the API and the web application. In MYPS production there is one: the web application is built into `Main/wwwroot` and the API serves it.

- The Vite proxy is why the code calls `/api/...` and never a full address.

## Session 2 – The Database

***Follow along***

```bash
git switch --detach lab-01
```

Start the API. It creates `api/InfraLite.Api/infralite.db` and fills it with the sample data.

***Walkthrough***

**The entities.** Each class in `api/.../Models/` is a table. `Road`, `RoadSection` and `Bridge` copy the MYPS future-infrastructure tables in a simpler form, with lookup tables for classification, region and DEO.

```csharp
public class RoadSection : AuditedEntity
{
    public int Id { get; set; }
    public string SectionCode { get; set; } = string.Empty;   // the Section ID people see
    public int RoadId { get; set; }
    public Road? Road { get; set; }
    public int DeoId { get; set; }
    public Deo? Deo { get; set; }
    public double LengthM { get; set; }                       // computed from Path
    public List<GeoPoint> Path { get; set; } = new();         // the line on the map
    public List<Bridge> Bridges { get; set; } = new();
}
```

`AuditedEntity` adds `CreatedBy`, `CreatedDate`, `UpdatedBy` and `UpdatedDate`, the same four columns MYPS keeps on its tables.

**The DbContext.** `api/.../Data/InfraLiteDbContext.cs` says how the classes become tables: lengths, unique indexes, and what happens to children when a parent is deleted.

```csharp
b.Entity<RoadSection>(e =>
{
    e.Property(x => x.SectionCode).HasMaxLength(30).IsRequired();
    e.HasIndex(x => x.SectionCode).IsUnique();
    // Restrict = the database refuses to delete a road that still has sections.
    e.HasOne(x => x.Road).WithMany(r => r.Sections).HasForeignKey(x => x.RoadId)
     .OnDelete(DeleteBehavior.Restrict);
    // The line is a list of points saved as one JSON text column.
    e.OwnsMany(x => x.Path, p => p.ToJson());
});
```

**Creating and seeding.** `Program.cs` creates the database on start and runs `SeedData`:

```csharp
db.Database.EnsureCreated();
SeedData.Run(db);
```

`EnsureCreated` keeps the training setup to one step. A production system such as MYPS changes its database with migration scripts instead.

**The sample data.** `api/.../Data/SeedData.cs` adds five Mindanao regions, ten DEOs, six roads, seven sections and five bridges. Section lengths come from `Rules/GeoMath.cs`, which measures the distance between map points. Session 5 explains it.

**The first endpoint.** `Controllers/LookupsController.cs` returns the dropdown values in one call. It reads with `Select`, so only the needed columns leave the database:

```csharp
var deos = await db.Deos.OrderBy(d => d.RegionId).ThenBy(d => d.Name)
    .Select(d => new DeoOptionDto(d.Id, d.Name, d.RegionId, "Region " + d.Region!.Code))
    .ToListAsync();
```

![Swagger with GET /api/lookups executed, showing the request URL and a response body listing the three road classifications](images/wd-02-swagger-lookups.png)

*Figure 2. GET /api/lookups in Swagger.*

***Try it***

- In Swagger, run `GET /api/lookups`. Count the classifications, regions and DEOs.

- Install the **SQLite Viewer** extension in VS Code and open `infralite.db`. Look at the `RoadSections` table and its `Path` column: the line is stored as JSON text.

***Check***

`GET /api/lookups` returns 3 classifications, 5 regions and 10 DEOs.

***Key points***

- Entities are tables; the DbContext holds the rules the database enforces (unique, required, restrict).

- A DTO (here `DeoOptionDto`) is what the API sends. It is not the entity, so the API never exposes more than it means to.

- MYPS: the same pattern, with SQL Server instead of SQLite and the entities in `DBHelper/Models`.

## Session 3 – The Roads API

***Follow along***

```bash
git switch --detach lab-02
```

***Walkthrough — part 1: reading data***

`Controllers/RoadsController.cs` answers `/api/roads`. The list endpoint takes a search text and a page:

```csharp
[HttpGet]
public async Task<PagedResult<RoadDto>> List([FromQuery] ListQuery q)
{
    var query = db.Roads.AsNoTracking();
    if (!string.IsNullOrWhiteSpace(q.Search))
    {
        var pattern = $"%{q.Search.Trim()}%";
        query = query.Where(r => EF.Functions.Like(r.RoadCode, pattern) || EF.Functions.Like(r.Name, pattern));
    }
    var total = await query.CountAsync();
    var items = await query.OrderBy(r => r.RoadCode)
        .Skip(q.Skip).Take(q.SafePageSize)
        .Select(ToDto).ToListAsync();
    return new PagedResult<RoadDto>(items, total, q.SafePage, q.SafePageSize);
}
```

Points to notice:

- `AsNoTracking` — the rows are only read, so EF Core does not watch them for changes.

- The count is taken before `Skip` and `Take`, so the screen can show "1–10 of 23".

- `ToDto` is an expression, so EF Core turns it into SQL and the section count becomes a sub-query, not a second round trip.

![Swagger for InfraLite.Api with the endpoints grouped under Bridges, GeoJson, InfraLite.Api (the health check) and Lookups, each row showing its method and path](images/wd-01-swagger.png)

*Figure 3. Swagger lists every endpoint.*

***Walkthrough — part 2: rules and tests***

**Where the rules live.** Rules that need no database are in `Rules/RoadRules.cs`. They return every problem at once, keyed by the JSON field name:

```csharp
public static ValidationErrors Validate(RoadInput input)
{
    var errors = new ValidationErrors();
    var code = NormalizeCode(input.RoadCode);
    if (code.Length == 0)
        errors.Add("roadCode", "Enter a Road ID.");
    else if (code.Length < CodeMin || code.Length > CodeMax)
        errors.Add("roadCode", $"Road ID must be {CodeMin} to {CodeMax} characters.");
    else if (!CodePattern().IsMatch(code))
        errors.Add("roadCode", "Road ID can only use letters, numbers and dashes.");
    // ... name and classification ...
    return errors;
}
```

Rules that need the database, such as "the Road ID is not already used", are added by the controller:

```csharp
if (await db.Roads.AnyAsync(r => r.RoadCode == code && r.Id != id))
    errors.Add("roadCode", $"Road ID {code} is already used by another road.");
```

**How errors leave the API.** `InfraControllerBase.Invalid` turns the errors into the standard ASP.NET answer, status 400:

```json
{ "status": 400, "errors": { "roadCode": ["Road ID MN-R001 is already used by another road."] } }
```

A road that still has sections cannot be deleted. That is not a mistake in the input, so it gets status **409 Conflict** with a sentence in `detail`.

| Status | When |
| --- | --- |
| 200 / 201 / 204 | Read, created, deleted |
| 400 | The input breaks a rule. `errors` says which field and why. |
| 404 | The id does not exist. |
| 409 | The input is fine but the action would break the data, e.g. deleting a road with sections. |

**The tests.** Because `RoadRules` needs no database, it is tested directly. `api/InfraLite.Tests/RoadRulesTests.cs`:

```csharp
[Theory]
[InlineData("MN R001")]
[InlineData("MN_R001")]
public void Road_ID_allows_only_letters_numbers_and_dashes(string code)
{
    var input = Valid();
    input.RoadCode = code;
    Assert.Equal("Road ID can only use letters, numbers and dashes.",
        Assert.Single(RoadRules.Validate(input).For("roadCode")));
}
```

***Try it***

- In Swagger, run `GET /api/roads` with `search` = `davao`. One road comes back.

- `POST /api/roads` with `{ "roadCode": "mn-r001", "name": "Test", "classificationId": 1 }`. The answer is 400 on `roadCode`. Note that the lower-case code was compared in capitals.

- `POST /api/roads` with `{}`. All three fields are reported at once.

- `DELETE /api/roads/1`: 409. `DELETE /api/roads/6` (MN-R006, no sections): 204.

- From the repository folder run `dotnet test`. Then change one message in `RoadRules.cs`, run the tests again and read the failure. Undo the change.

***Check***

`dotnet test` passes, and each Swagger call above gives the status shown.

***Key points***

- Keep rules in one place, apart from the controller, so they can be tested without a database.

- Report every problem in one answer, by field, so the screen can show each under its input.

- MYPS: rules such as Road ID formats live in `Helpers` and are tested in `MYPS.UnitTests`; the same 400 / 409 meanings apply.

## Session 4 – The Roads Screen

***Follow along***

```bash
git switch --detach lab-03
```

Open http://localhost:5173. The Roads tab appears (Figure 1).

***Walkthrough***

**Routes.** `web/src/App.tsx` maps addresses to screens. `/infra` is a page with tabs, and each tab is a child route:

```tsx
<Route path="infra" element={<InfraPage />}>
  <Route path="roads" element={<RoadsTab />} />
</Route>
```

**Typed API calls.** `web/src/api/types.ts` describes what the API sends, and `web/src/api/roads.ts` wraps each endpoint:

```ts
export const roadsApi = {
  list: (q: ListQuery) => api.get<Paged<Road>>('/roads', { params: q }).then((r) => r.data),
  create: (input: RoadInput) => api.post<Road>('/roads', input).then((r) => r.data),
  update: (id: number, input: RoadInput) => api.put<Road>(`/roads/${id}`, input).then((r) => r.data),
  remove: (id: number) => api.delete(`/roads/${id}`),
}
```

**One hook for every list.** `web/src/hooks/usePagedList.ts` holds the search text, the page, the loaded rows and any error, and reloads when one of them changes. The Roads, Road Sections and Bridges tabs all use it:

```tsx
const list = usePagedList(roadsApi.list)
// list.data, list.search, list.setSearch, list.page, list.setPage, list.reload
```

**Shared pieces.** `web/src/components/` holds what every screen reuses: `DataTable`, `Pager`, `SearchBox` (waits until typing pauses), `Modal`, `Field` and `ConfirmDelete`.

**The form shows what the API says.** `RoadForm.tsx` does not repeat the rules. It sends the form, and if the API answers 400 it puts each message under its field:

```tsx
try {
  const saved = road ? await roadsApi.update(road.id, form) : await roadsApi.create(form)
  onSaved(saved)
} catch (err) {
  const apiError = toApiError(err)   // web/src/api/errors.ts
  setErrors(apiError.fieldErrors)    // { roadCode: "Road ID MN-R001 is already used..." }
  setMessage(apiError.message)
}
```

![The Add road dialog with Road ID MN-R001 entered, a red banner saying Check the highlighted fields, and the message Road ID MN-R001 is already used by another road under the Road ID field](images/wd-04-road-error.png)

*Figure 4. The API's message under the field it belongs to.*

`ConfirmDelete` works the same way: when the API answers 409, the dialog shows the API's sentence.

![The Delete road MN-R001 dialog showing the message Road MN-R001 has 2 section(s). Delete its sections first.](images/wd-05-road-409.png)

*Figure 5. A delete refused by the API (409).*

***Try it***

- Type `davao` in the search box. One road remains, and the pager says "1–1 of 1".

- Click **Add road**, enter Road ID `MN-R001`, any name and a classification, and click **Add road**. Read the message under Road ID.

- Click **Delete** on MN-R001 and then **Delete** in the dialog. Read the message.

- Add a road `MN-R010`. Then click **Edit**, change its name and save. The "Last change" column shows "trainee".

***Check***

The add, edit and delete steps above behave as described, and the browser's developer tools (F12 → Network) show the `/api/roads` calls with status 400 and 409.

***Key points***

- The server is the one place that decides. The screen shows its answer; it does not guess.

- One hook and a few shared components make the second and third tabs short.

- MYPS: the same structure in `FE/src/pages`, with shared tables and dialogs in `FE/src/components`.

# Day 2 – Maps and GIS

## Session 5 – Road Sections and Drawing Lines

***Follow along***

```bash
git switch --detach lab-04
```

Restart the API, then open the **Road Sections** tab.

![The Road Sections tab listing seven sections with their road, DEO and region, length and bridge count](images/wd-06-sections.png)

*Figure 6. The Road Sections tab.*

***Walkthrough***

**Measuring on a sphere.** Map points are latitude and longitude in degrees. `Rules/GeoMath.cs` turns two points into metres with the haversine formula, and adds up the pieces of a line:

```csharp
public static double DistanceM(GeoPoint a, GeoPoint b)
{
    var dLat = Rad(b.Lat - a.Lat);
    var dLng = Rad(b.Lng - a.Lng);
    var h = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
          + Math.Cos(Rad(a.Lat)) * Math.Cos(Rad(b.Lat)) * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
    return 2 * EarthRadiusM * Math.Asin(Math.Min(1, Math.Sqrt(h)));
}
```

**The length is never typed in.** `RoadSectionsController` computes it from the line on every save, so it always matches the map:

```csharp
section.Path = SectionRules.ToPath(input.Path);
section.LengthM = Math.Round(GeoMath.PathLengthM(section.Path), 1);
```

**Rules for a line.** `Rules/SectionRules.cs` refuses a line with fewer than two points, a point outside the Philippines (usually latitude and longitude swapped) or a line with no length. The controller adds one rule across tables: a changed line must still reach the end of every bridge already on the section.

**The map in React.** `web/src/components/map/BaseMap.tsx` is a Leaflet map with OpenStreetMap tiles. `DrawLine.tsx` listens for clicks and draws the line:

```tsx
useMapEvents({
  click: (e) => onAdd({ lat: round6(e.latlng.lat), lng: round6(e.latlng.lng) }),
})
return <Polyline positions={path.map(toTuple)} pathOptions={{ color, weight: 5 }} />
```

The form shows the length while you draw, using the same formula in TypeScript (`web/src/utils/geo.ts`). The API still computes the saved length itself.

![The Edit section MN-R003-S02 dialog: Road, Section ID and DEO fields, a length of 40.37 km, and a map of the section from Koronadal to Polomolok with its four points](images/wd-07-section-form.png)

*Figure 7. A section's line on the map.*

***Try it***

- Click **Add section**. Choose road MN-R006, enter Section ID `MN-R006-S01` and a DEO. Click three points on the map near Malaybalay. Watch the length change, then click **Add section**. The message shows the length the API saved.

- Click **Undo last point** until one point is left and try to save. Read the message under the map.

- Edit MN-R001-S01 (it has a bridge). Click **Clear line**, draw a short line near the start and save. Read why it is refused.

- Delete a section that has bridges. Read the 409 message.

***Check***

The length shown in the form and the length in the "saved" message agree to within a metre.

***Key points***

- Leaflet uses `[latitude, longitude]`. Keep that order everywhere in the web code.

- Values that can be computed (length) are computed on the server, never trusted from the browser.

- MYPS: road section lengths are entered as numbers; InfraLite shows how a GIS can supply them.

## Session 6 – Bridges and Snapping to a Line

***Follow along***

```bash
git switch --detach lab-05
```

Open the **Bridges** tab and click **Add bridge**.

***Walkthrough***

**Chainage.** A bridge's **From** is its chainage: the distance along the section, from the section's first point, to where the bridge starts. MYPS bridges carry the same From, Length, Carriageway and Overall Width.

**Snapping.** When you click the map, the form finds the nearest spot on the section's line and works out how far along the line it is. `GeoMath.Locate` (API) and `snapToPath` (web) are the same algorithm. For each piece of the line it finds the closest point, and keeps the closest overall:

```csharp
// t = how far along this piece (0 = at a, 1 = at b) the nearest spot is.
var t = lengthSq == 0 ? 0 : Math.Clamp(-(ax * dx + ay * dy) / lengthSq, 0, 1);
var distance = Math.Sqrt(Math.Pow(ax + t * dx, 2) + Math.Pow(ay + t * dy, 2));
if (best is null || distance < best.DistanceM)
    best = new PathPosition(distance, along + t * pieceLength, /* the snapped point */ ...);
along += pieceLength;
```

The form then fills in **From** and moves the yellow dot onto the line:

```tsx
const pos = snapToPath(section.path, clicked)!
setForm((f) => ({ ...f, location: pos.snapped, fromM: String(Math.round(pos.chainageM * 10) / 10) }))
```

![The Add bridge dialog for MN-B006 on section MN-R002-S01: From filled in as 13154.3, the section length 16.49 km, the bridge end 13.19 km, and the map with the bridge snapped onto the coast road near Bugo](images/wd-08-bridge-form.png)

*Figure 8. A bridge snapped onto its section, with From filled in.*

**Rules across fields and tables.** `Rules/BridgeRules.cs` receives the bridge and its section, so it can check:

| Rule | Field in the answer |
| --- | --- |
| From ≥ 0, Length > 0, Overall width > 0 | the field itself |
| From + Length is not past the end of the section | `lengthM` (or `fromM` if From is already past the end) |
| Carriageway, if given, is not wider than the overall width | `carriagewayM` |
| The bridge is within 50 m of the section's line | `location` |

The last rule is checked again on the server with `GeoMath.Locate`, so a bridge sent straight to the API, without the form, is still checked.

Empty number boxes are sent as `null` (`double?` in C#, `number | null` in TypeScript), so the API can say "Enter the bridge length in metres" instead of saving 0.

![The Bridges tab listing six bridges with their section, From, length, width and carriageway](images/wd-09-bridges.png)

*Figure 9. The Bridges tab after adding MN-B006.*

***Try it***

- Add a bridge on MN-R002-S01 by clicking near the line. Read the note under the map: how far it snapped and the From it filled in.

- Before saving, change **From** to a number larger than the section length. Save and read the message under Length.

- Enter a Carriageway wider than the Overall width. Save and read the message.

- In Swagger, `POST /api/bridges` with a location far from the section. Read the `location` error.

***Check***

A bridge placed by clicking saves without errors, and each broken rule above is reported under its own field.

***Key points***

- Points snap to lines; chainage is distance along the line, not straight-line distance.

- A rule that the screen helps with (snapping) is still enforced by the API.

- Rules that need another table's data receive that data as a parameter, so they stay testable (`BridgeRulesTests.cs`).

## Session 7 – GeoJSON and the Network Map

***Follow along***

```bash
git switch --detach lab-06
```

Open the **Map** page from the header.

***Walkthrough***

**GeoJSON.** `Controllers/GeoJsonController.cs` answers `GET /api/geojson` with one `FeatureCollection`: a `LineString` for each section and a `Point` for each bridge, each with its details in `properties`. Any GIS tool reads it: QGIS, geojson.io, Leaflet.

```csharp
geometry = new
{
    type = "LineString",
    coordinates = r.Section.Path.Select(p => new[] { p.Lng, p.Lat }),
},
```

GeoJSON writes **longitude first**, `[lng, lat]`, the opposite of Leaflet's `[lat, lng]`. Swapping them is the most common GIS bug; the "inside the Philippines" rule from Session 5 catches it on input.

![The raw GeoJSON from /api/geojson in the browser, a FeatureCollection whose features have LineString and Point geometries with longitude first](images/wd-11-geojson.png)

*Figure 10. The network as GeoJSON.*

**Drawing GeoJSON.** `web/src/pages/map/MapPage.tsx` hands the whole collection to Leaflet's `GeoJSON` layer and says how to draw each feature:

```tsx
<GeoJSON
  data={data}
  style={(f) => ({ color: colorFor(f?.properties.classification ?? ''), weight: 5 })}
  pointToLayer={(f, latlng) => L.circleMarker(latlng, { radius: 7, color: colorFor(f.properties.classification) })}
  onEachFeature={(f, layer) => layer.bindPopup(f.properties.kind === 'section' ? sectionPopup(f.properties) : bridgePopup(f.properties))}
/>
```

Popups are HTML text, so every value from the database goes through `esc()` first. Without it, a road named `<script>…` would run as code in the browser.

![The Network map page: Mindanao with the sample sections coloured by classification, bridges as circles, a legend, and an open popup for bridge MN-B004](images/wd-10-map.png)

*Figure 11. The Map page.*

***Try it***

- Open http://localhost:5080/api/geojson, select everything and copy it. Paste it into https://geojson.io. The same lines and points appear on its map.

- On the Map page, click a section and a bridge and compare the popups with the tables.

- Add a section on the Road Sections tab, then reload the Map page. The new line appears in its road's classification colour.

***Check***

On fresh sample data the Map page says "7 road sections and 5 bridges. Click one for details.", with more if you added some, and every feature has a popup.

***Key points***

- GeoJSON is the common language between web maps and GIS tools; remember `[lng, lat]`.

- Style by attribute (here, classification) to make a map readable.

- Escape any data you put into HTML.

## Session 8 – Guided Exercise

Work in pairs on `main`. Create a branch first:

```bash
git switch main
git switch -c exercise
```

Choose one exercise. The facilitator goes round the room, and the last 15 minutes are for each pair to show the result.

***Exercise A — Add a Remarks field to roads (full stack)***

1. `api/.../Models/Road.cs` — add `public string? Remarks { get; set; }`.

2. `api/.../Data/InfraLiteDbContext.cs` — limit it: `e.Property(x => x.Remarks).HasMaxLength(500);`.

3. `api/.../Dtos/RoadDtos.cs` — add `Remarks` to `RoadDto` and `RoadInput`.

4. `api/.../Rules/RoadRules.cs` — refuse more than 500 characters, on the field `remarks`. Add a test.

5. `api/.../Controllers/RoadsController.cs` — copy it in `Apply` and in `ToDto`.

6. `web/src/api/types.ts` — add `remarks` to `Road` and `RoadInput`.

7. `web/src/pages/infra/RoadForm.tsx` — add a text area with a `Field` that shows `errors.remarks`.

8. Stop the API, delete `infralite.db` (the database is created again with the new column) and test.

***Exercise B — Filter the map by region***

Add an optional `regionId` to `GET /api/geojson` that keeps only sections whose DEO is in that region, and the bridges on them. Add a region dropdown to the Map page, using `useLookups()`.

***Exercise C — Long sections only***

Add an optional `minLengthKm` to `GET /api/road-sections` and a "Longer than … km" box to the Road Sections tab.

***Check***

`dotnet test` still passes, and the new field or filter works from the screen.

# Assessment

Answer the questions on your own. The answer key is at the end of this chapter.

## Questions

1. Why does the browser call `/api/roads` and not `http://localhost:5080/api/roads` during development?

2. Which file decides that a road with sections cannot be deleted at the database level, and which line?

3. What is the difference between `RoadDto` and `Road`?

4. A request to create a road has an empty name and a Road ID that is already used. How many errors does the API return, and with which status?

5. Why are `RoadRules` and `BridgeRules` easy to unit-test?

6. Deleting a road that has sections returns which status code, and why not 400?

7. What does `usePagedList` keep track of?

8. Where does a section's length come from, and why is it not typed in?

9. In which order does Leaflet write a coordinate, and in which order does GeoJSON?

10. What is a bridge's chainage (From)?

11. The screen already snaps a bridge onto the line. Why does the API check the distance to the line again?

12. Why does `MapPage.tsx` pass database values through `esc()` before putting them in a popup?

## Answer Key

1. Vite's proxy (`web/vite.config.ts`) forwards `/api` to port 5080. The browser sees one address, so no CORS setup is needed.

2. `InfraLiteDbContext.cs`: `.OnDelete(DeleteBehavior.Restrict)` on the section's relationship to its road.

3. `Road` is the entity (the table). `RoadDto` is what the API sends: it adds the classification name and the section count, and leaves out the linked objects such as the list of sections.

4. Two errors, one on `name` and one on `roadCode`, in one answer with status 400.

5. They need no database. They take plain objects (and the section, for bridges) and return the errors.

6. 409 Conflict. The input is valid; it is the state of the data (existing sections) that prevents the action.

7. The search text, the current page, the loaded page of rows, loading and error state, and a `reload` function.

8. From the line drawn on the map: the API adds up the haversine distance between its points on every save. A computed value cannot disagree with the map.

9. Leaflet: `[latitude, longitude]`. GeoJSON: `[longitude, latitude]`.

10. The distance along the section, from its first point, to where the bridge starts.

11. The API is the only place that decides. A request can reach it without the form (Swagger, another program), so every rule is enforced there.

12. A popup is HTML. Escaping stops text from the database being run as code in the browser.

# Reference

## API Endpoints

| Method and path | What it does |
| --- | --- |
| `GET /api/health` | Is the API up? |
| `GET /api/lookups` | Classifications, regions and DEOs for the dropdowns |
| `GET /api/roads?search=&page=&pageSize=` | One page of roads |
| `GET /api/roads/{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` | One road; add, change, delete |
| `GET /api/road-sections?search=&roadId=&page=&pageSize=` | One page of sections, with their lines |
| `GET /api/road-sections/{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` | One section; add, change, delete |
| `GET /api/bridges?search=&roadSectionId=&page=&pageSize=` | One page of bridges |
| `GET /api/bridges/{id}`, `POST`, `PUT /{id}`, `DELETE /{id}` | One bridge; add, change, delete |
| `GET /api/geojson` | All sections and bridges as one GeoJSON FeatureCollection |

## Validation Rules

| Record | Rule | Field |
| --- | --- | --- |
| Road | Road ID required, 3–20 characters, letters, numbers and dashes, unique | `roadCode` |
| Road | Name required, at most 200 characters | `name` |
| Road | Classification chosen from the list | `classificationId` |
| Road | Cannot be deleted while it has sections | 409 |
| Section | Section ID required, 3–30 characters, letters, numbers and dashes, unique | `sectionCode` |
| Section | Road and DEO chosen from the lists | `roadId`, `deoId` |
| Section | At least 2 points, all inside the Philippines, with some length | `path` |
| Section | A changed line still reaches the end of every bridge on it | `path` |
| Section | Cannot be deleted while it has bridges | 409 |
| Bridge | Bridge ID required, 3–20 characters, unique; name required | `bridgeCode`, `name` |
| Bridge | From ≥ 0; Length > 0; Overall width > 0 | `fromM`, `lengthM`, `overallWidthM` |
| Bridge | From + Length within the section's length | `lengthM` or `fromM` |
| Bridge | Carriageway, if given, not wider than the overall width | `carriagewayM` |
| Bridge | Placed within 50 m of the section's line | `location` |

## InfraLite Compared with MYPS

| MYPS (Infrastructure Management) | InfraLite |
| --- | --- |
| SQL Server | SQLite (one file) |
| Roads, Road Sections and Bridges tabs | The same three tabs |
| Text IDs `RoadId`, `RoadSectionId`, `BridgeId` | `RoadCode`, `SectionCode`, `BridgeCode`; the database key is `Id` |
| Section length entered as a number | Section length computed from the line on the map |
| Bridge From, Length, Carriageway, Overall Width | The same, plus a map location snapped onto the section |
| Signed-in user in CreatedBy and UpdatedBy | Always "trainee" (no login) |
| Imports, DEO scope, user groups | Not included |

## Glossary

| Term | Meaning |
| --- | --- |
| API | The program that holds the rules and the data, and answers requests from the web application. |
| Chainage | Distance along a road or section from its start point. A bridge's From. |
| CRUD | Create, read, update, delete: the four basic operations on a record. |
| DbContext | The Entity Framework Core class that knows the tables and talks to the database. |
| DTO | Data transfer object: the shape the API sends or receives, separate from the table. |
| EF Core | Entity Framework Core, the .NET library that maps classes to database tables. |
| GeoJSON | A standard JSON format for map features (points, lines, areas) and their properties. |
| Haversine | A formula for the distance between two points on a sphere from their latitude and longitude. |
| Leaflet | The JavaScript map library used by InfraLite and MYPS. |
| SQLite | A database kept in a single file, with no server to install. |
| Swagger | A web page, generated from the API, that lists its endpoints and lets you call them. |
| Tag | A git label on one commit. Each lab ends at a tag. |
| Vite | The development server and build tool for the web application. |
