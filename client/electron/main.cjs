const { app, BrowserWindow, nativeTheme } = require('electron')
const { spawn } = require('child_process')
const path = require('path')
const http = require('http')

const API_HOST = 'http://127.0.0.1:5000'
const isDev = process.env.WDMS_DEV === '1'
let apiProcess = null
let mainWindow = null

function waitForApi(maxAttempts = 80) {
  return new Promise((resolve, reject) => {
    let attempts = 0
    const check = () => {
      http.get(`${API_HOST}/api/health`, (res) => {
        if (res.statusCode === 200) resolve()
        else retry()
      }).on('error', retry)
    }
    const retry = () => {
      if (++attempts >= maxAttempts) reject(new Error('تعذر تشغيل الخادم المحلي'))
      else setTimeout(check, 400)
    }
    check()
  })
}

function startApi() {
  const root = path.join(__dirname, '..', '..')
  const project = path.join(root, 'src', 'WDMS.Api', 'WDMS.Api.csproj')
  apiProcess = spawn('dotnet', ['run', '--project', project, '--urls', API_HOST], {
    cwd: root,
    shell: true,
    windowsHide: true,
    stdio: 'ignore',
  })
}

function createWindow() {
  nativeTheme.themeSource = 'light'
  mainWindow = new BrowserWindow({
    width: 1480,
    height: 940,
    minWidth: 1120,
    minHeight: 720,
    show: false,
    title: 'WDMS — إدارة المخزن والتوزيع',
    backgroundColor: '#0b1220',
    autoHideMenuBar: true,
    webPreferences: {
      preload: path.join(__dirname, 'preload.cjs'),
      contextIsolation: true,
      nodeIntegration: false,
    },
  })

  mainWindow.once('ready-to-show', () => mainWindow.show())

  if (isDev) {
    mainWindow.loadURL('http://localhost:5173')
    if (process.env.WDMS_DEVTOOLS === '1') mainWindow.webContents.openDevTools({ mode: 'detach' })
  } else {
    mainWindow.loadFile(path.join(__dirname, '..', 'dist', 'index.html'))
  }
}

app.whenReady().then(async () => {
  startApi()
  try {
    await waitForApi()
    createWindow()
  } catch (err) {
    const { dialog } = require('electron')
    dialog.showErrorBox('WDMS', `${err.message}\n\nتأكد من تثبيت .NET 8 SDK`)
    app.quit()
  }
})

app.on('window-all-closed', () => {
  if (process.platform !== 'darwin') app.quit()
})

app.on('before-quit', () => {
  if (apiProcess && !apiProcess.killed) {
    spawn('taskkill', ['/pid', String(apiProcess.pid), '/f', '/t'], { shell: true })
  }
})
