import * as fs from 'fs';
import * as path from 'path';
import { pathToFileURL } from 'url';

/**
 * Prints a clickable file:// URL to the HTML report after the run (IDE terminals often
 * do not auto-open the browser from the built-in HTML reporter).
 */
async function globalTeardown(): Promise<void> {
  const reportIndex = path.resolve(__dirname, 'playwright-report', 'index.html');
  if (!fs.existsSync(reportIndex)) {
    return;
  }

  const fileUrl = pathToFileURL(reportIndex).href;
  const reportDir = path.resolve(__dirname, 'playwright-report');
  const separator = '='.repeat(72);

  console.log(`\n${separator}`);
  console.log('Playwright HTML report:');
  console.log(`  ${fileUrl}`);
  console.log(`  Folder: ${reportDir}`);
  console.log(`  CLI: npx playwright show-report "${reportDir}"`);
  console.log(`${separator}\n`);
}

export default globalTeardown;
