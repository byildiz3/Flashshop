import type { RequestLogEntry  } from "../types/product";

interface RequestLogProps{
    entries:RequestLogEntry[]
}

export function RequestLog({entries}: RequestLogProps){
    if(entries.length === 0){
        return <p>Henüz istek yok</p>
    }

    return (
        <table>
            <thead>
                <tr>
                <th>Saat</th>
                <th>İstek</th>
                <th>Durum</th>
                <th>Cache</th>
                <th>Süre</th> 
                </tr>
            </thead>
            <tbody>
                {entries.map((entry) => (
                    <tr key={entry.id}>
                        <td>{entry.time}</td>
                        <td>{entry.method} {entry.url}</td>
                        <td>{entry.status}</td>
                        <td>{formatCacheStatus(entry.CacheStatus)}</td>
                        <td>{entry.durationMs !== null ? `${entry.durationMs.toFixed(1)} ms` : '-'}</td>
                    </tr>
                ))}
            </tbody>
        </table>
    )
}


function formatCacheStatus(status: RequestLogEntry['CacheStatus']){
    if(status==='HIT') return 'HIT';
    if(status==='MISS') return 'MISS';
    return '-';
}