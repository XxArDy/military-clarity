const fs = require('fs');
const path = require('path');

const rootDir = path.join(__dirname, 'src');

function removeComments(content, simple = false) {
  if (simple) {
    // For CSS
    return content.replace(/\/\*[\s\S]*?\*\//g, '');
  }

  // For TS/JS - handle strings and regex literals to avoid removing // inside them
  return content.replace(
    /("(?:\\[\s\S]|[^"\\])*"|'(?:\\[\s\S]|[^'\\])*'|`(?:\\[\s\S]|[^`\\])*`)|(\/\*[\s\S]*?\*\/)|(\/\/.*)/g,
    (match, str, blockComment, lineComment) => {
      if (str) return str; // Keep strings
      return ''; // Remove comments
    }
  );
}

function removeHtmlComments(content) {
  return content.replace(/<!--[\s\S]*?-->/g, '');
}

function processFile(filePath) {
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

  // formatting cleanup - remove empty lines resulting from comment removal if needed
  // newContent = newContent.replace(/^\s*[\r\n]/gm, '');

  if (newContent !== content) {
    fs.writeFileSync(filePath, newContent, 'utf8');
    console.log(`Cleaned: ${filePath}`);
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

console.log('Starting comment removal...');
traverseDir(rootDir);
console.log('Done.');
