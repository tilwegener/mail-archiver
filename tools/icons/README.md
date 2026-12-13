# Font Awesome in Mail Archiver

Mail Archiver serves **Font Awesome Free** locally. The UI does not fetch icons or load scripts from a third-party CDN. The `bi-*` class names in older views are compatibility hooks, not Bootstrap Icons assets.

To regenerate the subset:

```sh
npm pack @fortawesome/fontawesome-free@7.3.1
mkdir -p /tmp/mailarchiver-fontawesome
tar -xzf fortawesome-fontawesome-free-7.3.1.tgz -C /tmp/mailarchiver-fontawesome
node tools/icons/build.cjs /tmp/mailarchiver-fontawesome/package
```

The generated stylesheet, original WOFF2 fonts and license notice are bundled under `wwwroot/lib/fontawesome-free`.

## Optional Pro on your own installation

Download the Font Awesome 7 Pro **Web Fonts + CSS** files in your Font Awesome account. For a licensed deployment, mount the unpacked directory read-only at `/app/wwwroot/lib/fontawesome-pro` (it must contain `css/all.min.css` and `webfonts/`). Set the container environment variable `Ui__FontAwesomePro=true` when you recreate the app container. Existing Classic icons use the Pro font family when that stylesheet is present. The packaged Free icons remain the default.

Keep Pro files, npm credentials and kit tokens out of this public repository and its distributed image. No token is required by Mail Archiver itself.
