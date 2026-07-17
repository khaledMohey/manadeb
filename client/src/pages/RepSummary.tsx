import { useEffect, useState } from 'react'
import { getData } from '../lib/api'
import type { RepSummary as RepSummaryType } from '../types'
import { Card } from '../components/ui/Card'
import { Table, Th, Td } from '../components/ui/Table'
import { formatMoney } from '../lib/utils'

export function RepSummary() {
  const [items, setItems] = useState<RepSummaryType[]>([])
  useEffect(() => { getData<RepSummaryType[]>('/deliveries/summaries').then(setItems) }, [])

  return (
    <div>      <Card>
        <Table>
          <thead>
            <tr><Th>المندوب</Th><Th>أخذ</Th><Th>باع</Th><Th>رجع</Th><Th>حصل</Th><Th>متبقي</Th></tr>
          </thead>
          <tbody>
            {items.map((r) => (
              <tr key={r.representativeId}>
                <Td className="font-medium">{r.representativeName}</Td>
                <Td>{formatMoney(r.totalDelivered)}</Td>
                <Td>{formatMoney(r.totalSold)}</Td>
                <Td>{formatMoney(r.totalReturned)}</Td>
                <Td>{formatMoney(r.totalCollected)}</Td>
                <Td className="font-semibold text-brand-600">{formatMoney(r.remainingOnRep)}</Td>
              </tr>
            ))}
          </tbody>
        </Table>
      </Card>
    </div>
  )
}
