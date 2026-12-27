import { formatNumber } from '../../lib/format'

type CountRow = { key: string; label: string; count: number }

export function CountTable({ heading, rows }: { heading: string; rows: CountRow[] }) {
  return (
    <table>
      <thead>
        <tr>
          <th scope="col">{heading}</th>
          <th scope="col" className="number">
            Views
          </th>
        </tr>
      </thead>
      <tbody>
        {rows.map((row) => (
          <tr key={row.key}>
            <td>{row.label}</td>
            <td className="number">{formatNumber(row.count)}</td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}
