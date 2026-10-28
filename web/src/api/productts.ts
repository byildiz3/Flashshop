import type { ProductDto } from "../types/product";

const API_BASE_URL= 'https://localhost:7021'

export async function getProducts(page=1,pageSize=20): Promise<ProductDto[]> {
    const response =await fetch(`${API_BASE_URL}/api/products?page=${page}&pageSize=${pageSize}`);
    if(!response.ok){
        throw new Error(`API hatası : ${response.status}`)
    }
    return response.json();
}



