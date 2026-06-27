import http from 'http';
import fs from 'fs';
import path from 'path';
const dir = 'C:\\Projects\\coursehub\\LangLearn\\dist\\lang-learn\\browser';
const mime = { '.html':'text/html', '.js':'application/javascript', '.css':'text/css', '.json':'application/json', '.png':'image/png', '.svg':'image/svg+xml' };
const server = http.createServer((req, res) => {
  let fp = path.join(dir, req.url === '/' ? 'index.html' : req.url);
  if (!fs.existsSync(fp)) fp = path.join(dir, 'index.html');
  const ext = path.extname(fp);
  res.setHeader('Content-Type', mime[ext] || 'text/plain');
  fs.createReadStream(fp).pipe(res);
});
server.listen(4201, () => console.log('Server running on http://localhost:4201'));
