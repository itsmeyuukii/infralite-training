# InfraLite

A small training application for the **Web Development Training** of the Web-based MYPS (ICD-1).

InfraLite copies the basics of MYPS **Infrastructure Management**, the future road network of
**Roads → Road Sections → Bridges**, and adds a simple **GIS** layer: road sections are drawn as
lines on a map and bridges are placed as points on their section. It uses the same stack as MYPS
in a simpler form, with a **SQLite** database so there is no database server to install.

It is **not** the MYPS code. The data is made-up sample data placed in Mindanao.

| Part | Technology |
|---|---|
| API | .NET 8 Web API, Controllers, Entity Framework Core 8, Swagger |
| Database | SQLite: one file (`infralite.db`), created and seeded on first run |
| Web | React 19, TypeScript, Vite, Tailwind CSS 4, axios, React Router |
| Map | Leaflet + react-leaflet, OpenStreetMap tiles (needs internet) |
| Tests | xUnit |

## What to install

| Tool | Version | Check with |
|---|---|---|
| .NET SDK | 8.0 or newer | `dotnet --version` |
| Node.js | 20 or newer (LTS) | `node -v` |
| Git | any recent | `git --version` |
| Editor | VS Code (C# Dev Kit extension) or Visual Studio 2022 | |

There is no database to install. SQLite is a file that the API creates.

## Run it

Use two terminals.

**Terminal 1: the API**

```bash
cd api/InfraLite.Api
dotnet run
```

The API listens on http://localhost:5080. Swagger is at http://localhost:5080/swagger.
On the first run it creates `infralite.db` and fills it with the sample data.

**Terminal 2: the web app**

```bash
cd web
npm install      # first time only
npm run dev
```

Open http://localhost:5173. Vite forwards every `/api/...` call to the API, so there is no CORS
setup.

**Tests** (from the repo root)

```bash
dotnet test
```

The tests cover the validation rules and the map maths (`api/InfraLite.Api/Rules/`).

**Start over with fresh sample data:** stop the API, delete `api/InfraLite.Api/infralite.db`,
and run it again.

## The labs

The course is a series of labs. Each lab ends at a git tag (`lab-00` … `lab-06`), and `main` is
the finished app. To start a lab, branch from the tag of the lab before it:

```bash
git switch -c my-lab-03 lab-02     # start Lab 03 from the end of Lab 02
```

If you fall behind, branch from the tag of the lab you want to join. To see what a lab changed:

```bash
git diff lab-02 lab-03 --stat
```

| Tag | Lab | You build |
|---|---|---|
| `lab-00` | Setup | Both apps running; React calls `/api/health` through the Vite proxy |
| `lab-01` | Database | EF Core + SQLite, the entity classes, lookup tables, sample data, `GET /api/lookups` |
| `lab-02` | Roads API | CRUD, search and paging, validation rules, unit tests |
| `lab-03` | Roads screen | Page layout, Roads table with search and paging, add/edit form showing API errors |
| `lab-04` | Road Sections + drawing lines | Sections API, length computed from the line, a map to draw the section |
| `lab-05` | Bridges + placing points | Bridges API, chainage rules, click the map to place a bridge on its section |
| `lab-06` | Map + GeoJSON | `GET /api/geojson` and a Map page showing every section and bridge |

Step-by-step notes for each lab are in [docs/LABS.md](docs/LABS.md). The participant manual for the two-day code
walkthrough (course outline, every session, review questions) is [docs/manual/WEB-DEV-TRAINING-MANUAL.md](docs/manual/WEB-DEV-TRAINING-MANUAL.md).

## API

Swagger (http://localhost:5080/swagger) lists every endpoint and lets you try them.

| Method and path | What it does |
|---|---|
| `GET /api/health` | Is the API up? |
| `GET /api/lookups` | Classifications, regions and DEOs for the dropdowns |
| `GET /api/roads?search=&page=&pageSize=` | One page of roads |
| `GET /api/roads/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` | One road; add, change, delete |
| `GET /api/road-sections?search=&roadId=&page=&pageSize=` | One page of sections, with their lines |
| `GET /api/road-sections/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` | One section; add, change, delete |
| `GET /api/bridges?search=&roadSectionId=&page=&pageSize=` | One page of bridges |
| `GET /api/bridges/{id}` · `POST` · `PUT /{id}` · `DELETE /{id}` | One bridge; add, change, delete |
| `GET /api/geojson` | All sections and bridges as one GeoJSON FeatureCollection |

Invalid input gets **400** with a message per field. Not found gets **404**. Deleting a road that
has sections, or a section that has bridges, gets **409**.

## How it compares with MYPS

| MYPS (Infrastructure Management) | InfraLite |
|---|---|
| SQL Server | SQLite (a file) |
| Roads, Road Sections, Bridges tabs | The same three tabs |
| `RoadId`, `RoadSectionId`, `BridgeId` text IDs | `RoadCode`, `SectionCode`, `BridgeCode` (the database key is `Id`) |
| Section length entered | Section length computed from the line drawn on the map |
| Bridge From / Length / Carriageway / Overall Width | The same, plus a map location snapped onto the section |
| Signed-in user in CreatedBy / UpdatedBy | Always `trainee` (no login) |
| Imports, DEO scope, roles | Not included |

## Project layout

```text
InfraLite.sln
api/
  InfraLite.Api/          .NET 8 Web API
    Controllers/          one controller per resource
    Data/                 DbContext and sample data
    Models/               entity classes (database tables)
    Dtos/                 what the API sends and receives
    Rules/                validation and geometry rules (no database; unit tested)
  InfraLite.Tests/        xUnit tests for Rules/
web/
  src/
    api/                  axios client and typed API calls
    components/           shared UI (table, pager, form fields, map pieces)
    hooks/                usePagedList (search + paging for any list)
    pages/                one folder per screen
    utils/                geometry helpers used by the map
docs/
  LABS.md                 the lab guide
```

## Troubleshooting

| Problem | Fix |
|---|---|
| Web app says it cannot reach the API | Start the API in terminal 1 and check that it is on port 5080. |
| Port 5080 or 5173 already in use | Close the other copy, or change the port in `launchSettings.json` and set `INFRALITE_API_URL` before `npm run dev`. |
| The map is grey | The tiles come from OpenStreetMap and need internet. The roads and bridges still show. |
| Sample data looks wrong after editing models | Delete `infralite.db` and run the API again. |
