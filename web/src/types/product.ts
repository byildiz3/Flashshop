export type CacheStatus = 'HIT' | 'MISS' | null;
export interface RequestLogEntry{
    id:number;
    time:string;
    method:string;
    url:string;
    status:number;
    CacheStatus:CacheStatus;
    durationMs:number|null;
}

export interface ApiResult<T>{
    data: T;
    log: RequestLogEntry
}

export interface ProductDto{
    id:number,
    name:string,
    price:number,
    stock:number,
    category:string
}