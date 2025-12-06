const fs = require('fs');
const path = require('path');

// Hardcoding path to avoid Cwd issues if any
const rootDir = 'd:/ХНТУ/курсач/client/src/app';

console.log('Script started');
try {
  console.log(`Processing directory: ${rootDir}`);
  if (!fs.existsSync(rootDir)) {
    console.error('Directory does not exist!');
    process.exit(1);
  }
} catch (e) {
  console.error('Error checking directory:', e);
}

function removeComments(content, simple = false) {
  if (simple) {
    return content.replace(/\/\*[\s\S]*?\*\//g, '');
  }
  return content.replace(
    /("(?:\\[\s\S]|[^"\\])*"|'(?:\\[\s\S]|[^'\\])*'|`(?:\\[\s\S]|[^`\\])*`)|(\/\*[\s\S]*?\*\/)|(\/\/.*)/g,
    (match, str) => {
      if (str) return str;
      return '';
    }
  );
}

function removeHtmlComments(content) {
  return content.replace(/<!--[\s\S]*?-->/g, '');
}

function processFile(filePath) {
  try {
    const ext = path.extname(filePath);
    let content = fs.readFileSync(filePath, 'utf8');
    let newContent = content;

    if (ext === '.ts' || ext === '.js') {
      newContent = removeComments(content);
    } else if (ext === '.css' || ext === '.scss') {
      newContent = removeComments(content, true);
    } else if (ext === '.html') {
      newContent = removeHtmlComments(content);
    }

    if (newContent !== content) {
      fs.writeFileSync(filePath, newContent, 'utf8');
      console.log(`Cleaned: ${filePath}`);
    }
  } catch (err) {
    console.error(`Error processing ${filePath}:`, err);
  }
}

function traverseDir(dir) {
  const files = fs.readdirSync(dir);
  for (const file of files) {
    const fullPath = path.join(dir, file);
    const stat = fs.statSync(fullPath);
    if (stat.isDirectory()) {
      traverseDir(fullPath);
    } else {
      if (['.ts', '.js', '.html', '.css', '.scss'].includes(path.extname(file))) {
        processFile(fullPath);
      }
    }
  }
}

console.log('Starting traversal...');
traverseDir(rootDir);
console.log('Traversal complete.');
