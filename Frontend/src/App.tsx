import { useState } from 'react'
import { soapRequest } from './services/soapClient'

export function App() {
  const [users, setUsers] = useState<string>('')

  async function loadUsers() {
    const xml = `<?xml version="1.0" encoding="utf-8"?>
    <soap:Envelope xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns:soap="http://schemas.xmlsoap.org/soap/envelope/">
      <soap:Body>
        <GetAll xmlns="http://tempuri.org/">
          <page>1</page>
          <pageSize>10</pageSize>
        </GetAll>
      </soap:Body>
    </soap:Envelope>`
    const res = await soapRequest('/soap/UserService.svc', 'http://tempuri.org/IUserService/GetAll', xml)
    setUsers(res.slice(0, 500))
  }

  return (
    <div style={{ padding: 16, fontFamily: 'system-ui' }}>
      <h1>SIH Dashboard</h1>
      <nav style={{ display: 'flex', gap: 8 }}>
        <button onClick={loadUsers}>Load Users (SOAP)</button>
      </nav>
      <pre style={{ whiteSpace: 'pre-wrap' }}>{users}</pre>
    </div>
  )
}