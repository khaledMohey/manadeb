const { contextBridge } = require('electron')

contextBridge.exposeInMainWorld('wdms', {
  isDesktop: true,
  apiUrl: 'http://127.0.0.1:5000/api',
})
