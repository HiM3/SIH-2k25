export async function soapRequest(endpoint: string, action: string, xml: string): Promise<string> {
  const res = await fetch(endpoint, {
    method: 'POST',
    headers: {
      'Content-Type': 'text/xml; charset=utf-8',
      'SOAPAction': action
    },
    body: xml
  })
  const text = await res.text()
  return text
}