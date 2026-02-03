# Tailwind CSS Setup Instructions

## Initial Setup

1. **Install Node.js dependencies:**
   ```bash
   cd WebUI
   npm install
   ```

2. **Build Tailwind CSS:**
   ```bash
   npm run css:build
   ```

   This will generate the compiled CSS file at `WebUI/wwwroot/css/app.css`

## Development Workflow

### Option 1: Manual Build
Run this command whenever you make changes to Tailwind classes:
```bash
cd WebUI
npm run css:build
```

### Option 2: Watch Mode (Recommended for Development)
For automatic rebuilding during development:
```bash
cd WebUI
npx tailwindcss -i ./Styles/app.css -o ./wwwroot/css/app.css --watch
```

## Production Build

For production, the CSS is already minified by default when running:
```bash
npm run css:build
```

## What's Included

- **Tailwind CSS**: Utility-first CSS framework
- **Flowbite**: Component library built on Tailwind CSS
- **Responsive Design**: Mobile-first approach with responsive utilities
- **Modern Landing Page**: Complete homepage with hero, features, CTA, and footer sections

## File Structure

```
WebUI/
├── Styles/
│   └── app.css                 # Tailwind directives (source)
├── wwwroot/
│   └── css/
│       └── app.css             # Compiled Tailwind CSS (generated)
├── Components/
│   ├── Pages/
│   │   └── Home.razor          # Landing page
│   └── Layout/
│       ├── MainLayout.razor    # Main layout
│       └── NavMenu.razor       # Navigation menu
├── package.json                # npm dependencies
└── tailwind.config.js          # Tailwind configuration
```

## Customization

### Tailwind Configuration
Edit `WebUI/tailwind.config.js` to customize:
- Colors
- Fonts
- Spacing
- Breakpoints
- Plugins

### Flowbite Components
Flowbite components are available via CDN and can be used in any Razor component.
Documentation: https://flowbite.com/docs/getting-started/introduction/

## Important Notes

- The `wwwroot/css/app.css` file is generated and should not be edited directly
- Always make changes in `Styles/app.css` and rebuild
- Add `node_modules/` and `wwwroot/css/app.css` to `.gitignore` if not already present
