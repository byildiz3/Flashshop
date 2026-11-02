import type { ProductDto } from "../types/product";
import { request } from "./http";
 

export function getProducts(page:number,pageSize:number,categoryId?:number) {
    const params = new URLSearchParams({page:String(page),pageSize:String(pageSize)});
    if(categoryId) params.set('categoryId',String(categoryId));
    return request<ProductDto[]>('GET',`/api/products?${params}`); 
}

 export function updateProductPrice(id:number,newPrice:number){
    return request<void>('PUT',`/api/products/${id}/price`,{newPrice});
 }



