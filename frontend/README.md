# Spotora Frontend

Premium multi-city travel discovery frontend built with React, TypeScript, and Vite.  
Neumorphic design language with a calm, polished dashboard aesthetic.

## Tech Stack

- **React 19** + **TypeScript**
- **Vite** — fast dev server and build
- **React Router 7** — client-side routing
- **Axios** — HTTP client
- **CSS** — neumorphic design tokens, no heavy UI library

## Prerequisites

- Node.js 18+
- Backend running at `http://localhost:5000` (Spotora API)

## Getting Started

```bash
# Install dependencies
npm install

# Start dev server
npm run dev
```

The app runs at `http://localhost:5173` by default.

## Environment Variables

Copy `.env.example` to `.env` and adjust:

| Variable             | Default                  | Description          |
| -------------------- | ------------------------ | -------------------- |
| `VITE_API_BASE_URL`  | `http://localhost:5000`  | Backend API base URL |

## Project Structure

```
src/
├── api/          # Axios client + service modules
├── components/   # Reusable UI components
├── context/      # AuthContext, CityContext
├── hooks/        # Custom hooks (useApiData, re-exports)
├── layouts/      # Sidebar, TopBar, MainLayout, AuthLayout
├── pages/        # Page components
├── router/       # React Router config + CityRedirect
├── styles/       # Global CSS, design tokens, neumorphic primitives
├── types/        # TypeScript interfaces matching backend DTOs
├── utils/        # Formatting helpers
├── App.tsx       # Root component with providers
└── main.tsx      # Entry point
```

## Pages

| Route                          | Page          | Description                        |
| ------------------------------ | ------------- | ---------------------------------- |
| `/`                            | Redirect      | Redirects to selected city         |
| `/cities/:citySlug`            | Dashboard     | City overview with hero + modules  |
| `/cities/:citySlug/discover`   | Discover      | Places with search + filters       |
| `/cities/:citySlug/stay`       | Stay          | Accommodation listings             |
| `/cities/:citySlug/buy-local`  | Buy Local     | Local product listings             |
| `/favorites`                   | Favorites     | Authenticated user's saved places  |
| `/login`                       | Login         | Email + password sign in           |
| `/register`                    | Register      | Account creation                   |
| `/business`                    | Business      | Seller plans + monetization info   |

## Design System

The UI uses a **neumorphic** visual style:

- Soft raised/inset shadows (CSS custom properties)
- Layered radial gradient background
- Large border radii
- Premium spacing
- Calm color palette: cool gray-blue base with subtle mint/pink/blue accents
- Dashboard sidebar layout on desktop, stacked on mobile

All design tokens are in `src/styles/tokens.css`.  
Neumorphic primitives (`.neu-card`, `.neu-btn`, `.neu-input`, etc.) are in `src/styles/neumorphic.css`.

## Key Decisions

- **No Redux/MobX** — uses React Context for auth + city selection
- **No UI framework** — custom CSS for full control over the neumorphic aesthetic
- **Services pattern** — API calls are in `src/api/` service files, not in components
- **Typed responses** — all API responses use `ApiResponse<T>` matching the backend
- **Test IDs** — all interactive elements have `data-testid` attributes

## Build

```bash
npm run build
```

Output goes to `dist/`.
