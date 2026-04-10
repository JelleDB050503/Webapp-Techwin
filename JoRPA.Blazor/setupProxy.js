// Enable development server proxy for local development to avoid CORS issues
// This file runs when the development server starts
// Routes all /api and /odata requests to the backend at localhost:8000

const { createProxyMiddleware } = require('http-proxy-middleware');

module.exports = function(app) {
  app.use(
    '/odata',
    createProxyMiddleware({
      target: 'http://localhost:8000',
      changeOrigin: true,
      pathRewrite: {
        '^/odata': '/odata',
      },
    })
  );

  app.use(
    '/api',
    createProxyMiddleware({
      target: 'http://localhost:8000',
      changeOrigin: true,
      pathRewrite: {
        '^/api': '/api',
      },
    })
  );
};

