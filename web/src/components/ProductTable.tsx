import type { ProductDto } from "../types/product";
import { formatPrice } from "../utils/format";
interface ProductTableProps{
    products:ProductDto[]
}

interface ProductTableProps {
    products:ProductDto[],
    selectedId:number|null,
    onSelect : (product:ProductDto) => void;
}

export function ProductTable({products,selectedId,onSelect}: ProductTableProps){
    return (
        <table>
            <thead>
                <tr>
                    <th>#</th>
                    <th>Ad</th>
                    <th>Fiyat</th>
                    <th>Stok</th>
                    <th>Kategori</th>
                </tr>
            </thead>
            <tbody>
                {products.map((p) => (
                    <tr key={p.id} onClick={()=>onSelect(p)} className={p.id===selectedId ? 'selected':undefined}>
                        <td>{p.id}</td>
                        <td>{p.name}</td>
                        <td>{formatPrice(p.price)}</td>
                        <td>{p.stock}</td>
                        <td>{p.category}</td>
                    </tr>
                ))}
            </tbody>
        </table>
    )
}