// node tools/manual/shoot.js : salva le illustrazioni di figures.html in docs/manual/it/
const { chromium } = require('playwright');
const path = require('path');
(async () => {
  const b = await chromium.launch();
  const p = await b.newPage({ deviceScaleFactor: 2, viewport: { width: 1000, height: 800 } });
  await p.goto('file://' + path.resolve(__dirname, 'figures.html'), { waitUntil: 'load' });
  for (const id of await p.$$eval('.fig', e => e.map(x => x.id))) {
    await (await p.$('#' + id)).screenshot({ path: path.resolve(__dirname, '../../docs/manual/it', id + '.png') });
    console.log(id);
  }
  await b.close();
})();
