import { useState,type FormEvent } from "react";
import type { ProductDto } from "../types/product";
import { formatPrice } from "../utils/format";

interface PriceUpdateFormProps {
    product: ProductDto | null;
    onSubmit : (productId:number,newPrice:number) => Promise<void>;
}

type FormMessage = {type:'success' | 'error'; text:string};


export function PriceUpdateForm({product,onSubmit}: PriceUpdateFormProps){
    const [newPrice,setNewPrice] = useState('');
    const [message,setMessage] = useState<FormMessage | null>(null);
    const [submitting,setSubmitting] = useState(false);

    if(!product)
        {return <p>Fiyatını değiştirmek için tablodan bir ürün seç.</p>}

        async function handleSubmit(event:FormEvent<HTMLFormElement>) {
            event.preventDefault();
            setSubmitting(true);
            setMessage(null);


            try {
                await onSubmit(product.id,Number(newPrice));
                setMessage({type:'success',text:'Fiyat güncellendi'});
            } catch (error) {
                setMessage({type:'error',text : error instanceof Error ? error.message : 'Bilinmeyen bir hata oluştu' });
            }
            finally{
                setSubmitting(false);
            }
        }  
        
        return (
            <form onSubmit={handleSubmit} className="price-form">
                <strong>#{product.id} {product.name}</strong>
                <span>Şu anki Fiyat: {formatPrice(product.price)}</span>
                <input type="number" step="0.01" value={newPrice} onChange={(e) => setNewPrice(e.target.value)} placeholder="Yeni fiyat" required />
                <button type="submit" disabled={submitting}> {submitting ? 'Kaydediliyor...':'Fiyatı güncelle'}</button>
                {message && <p className={message.type}>{message.text}</p>}
            </form>
        )
}

