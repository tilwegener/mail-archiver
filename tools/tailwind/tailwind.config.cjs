module.exports = {
  content: {
    relative: true,
    files: ['../../Views/**/*.cshtml', '../../Controllers/**/*.cs', '../../wwwroot/js/*.js'],
  },
  darkMode: ['selector', '[data-theme="dark"]'],
  prefix: 'tw-',
  theme: {
    screens: { sm: '576px', md: '768px', lg: '992px', xl: '1200px', '2xl': '1400px' },
  },
  corePlugins: { preflight: false },
};
