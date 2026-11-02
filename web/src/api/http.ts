import type { ApiResult,CacheStatus,RequestLogEntry } from "../types/product";

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? "https://localhost:7021";
console.log('API_BASE_URL:', API_BASE_URL);
let nextLogId = 1;


function parseServerTiming(header: string | null) : number | null {
    if(!header) return null;
    const match = header.match(/dur=([\d.]+)/);
    return match ? Number(match[1]) : null;
}


export class ApiError extends Error{
    readonly status: number;
    readonly log: RequestLogEntry;

    constructor(message:string,status: number,log:RequestLogEntry){
        super(message);
        this.status=status,
        this.log = log;
    }
}

export async function request<T>(method:string,path:string,body?:unknown): Promise<ApiResult<T>> {
    const response = await fetch(`${API_BASE_URL}${path}`,{method,headers:body?{'Content-Type':'application/json'} : undefined,body:body?JSON.stringify(body): undefined});

    const log:RequestLogEntry = {
        id:nextLogId++,
        time:new Date().toLocaleTimeString('tr-TR'),
        method,
        url:path,
        status:response.status,
        CacheStatus:response.headers.get('X-Cache') as CacheStatus,
        durationMs:parseServerTiming(response.headers.get('Server-Timing'))
    };

    if(!response.ok){
        const problem = await response.json().catch(() => null);
        throw new ApiError(problem?.detail ?? `HTTP ${response.status}`,response.status,log)
    }

    const data = response.status ===204 ? (undefined as T):((await response.json()) as T);

    return {data,log};

}