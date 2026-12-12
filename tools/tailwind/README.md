# Tailwind CSS

From the repository root, install the locked dependencies and rebuild the stylesheet after changing Tailwind classes or editing any of the stylesheet sources in this directory.

```sh
npm ci --prefix tools/tailwind
npm run build --prefix tools/tailwind
```

Commit the generated `wwwroot/css/tailwind.css` with the source changes. The .NET and Docker builds serve that file directly. Tailwind uses the `tw-` prefix. Shared component styles in `components.css` define the element defaults and reusable controls. Native dialogs and popovers are wired up in `wwwroot/js/ui.js`.
