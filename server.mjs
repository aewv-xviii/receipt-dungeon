import { createServer } from "node:http";
import { readFile, stat } from "node:fs/promises";
import { dirname, extname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";

const projectRoot = dirname(fileURLToPath(import.meta.url));
const webRoot = join(projectRoot, "web");

const mimeTypes = new Map([
  [".html", "text/html; charset=utf-8"],
  [".css", "text/css; charset=utf-8"],
  [".js", "text/javascript; charset=utf-8"],
  [".mjs", "text/javascript; charset=utf-8"],
  [".png", "image/png"],
  [".ttf", "font/ttf"],
  [".md", "text/markdown; charset=utf-8"]
]);

function resolveRequestPath(pathname) {
  const decoded = decodeURIComponent(pathname);
  if (decoded === "/" || decoded === "/index.html") return join(webRoot, "index.html");
  if (decoded === "/app.js" || decoded === "/styles.css" || decoded.startsWith("/assets/")) {
    return join(webRoot, decoded.slice(1));
  }
  if (decoded.startsWith("/web/")) return join(projectRoot, decoded.slice(1));
  return join(projectRoot, decoded.replace(/^\/+/, ""));
}

async function fileForRequest(pathname) {
  const candidate = resolve(resolveRequestPath(pathname));
  const root = resolve(projectRoot);
  if (candidate !== root && !candidate.startsWith(`${root}\\`) && !candidate.startsWith(`${root}/`)) {
    return { status: 403 };
  }

  try {
    const info = await stat(candidate);
    if (info.isDirectory()) return { path: join(candidate, "index.html") };
    return { path: candidate };
  } catch {
    return { status: 404 };
  }
}

export function createReceiptServer() {
  return createServer(async (request, response) => {
    const url = new URL(request.url || "/", "http://localhost");
    const result = await fileForRequest(url.pathname);

    if (result.status) {
      response.writeHead(result.status, { "Content-Type": "text/plain; charset=utf-8" });
      response.end(result.status === 403 ? "Forbidden" : "Not found");
      return;
    }

    try {
      const body = await readFile(result.path);
      response.writeHead(200, {
        "Content-Type": mimeTypes.get(extname(result.path)) || "application/octet-stream",
        "Cache-Control": "no-cache"
      });
      response.end(body);
    } catch {
      response.writeHead(404, { "Content-Type": "text/plain; charset=utf-8" });
      response.end("Not found");
    }
  });
}

export async function startReceiptServer({ host = "0.0.0.0", port = 8212 } = {}) {
  const server = createReceiptServer();
  await new Promise(resolveListen => server.listen(port, host, resolveListen));
  return server;
}

if (typeof process !== "undefined" && process.argv?.[1]) {
  const entry = resolve(process.argv[1]);
  if (entry === fileURLToPath(import.meta.url)) {
    const host = process.env.HOST || "0.0.0.0";
    const port = Number(process.env.PORT || 8212);
    await startReceiptServer({ host, port });
    console.log(`Receipt Dungeon web server: http://${host}:${port}/`);
  }
}
