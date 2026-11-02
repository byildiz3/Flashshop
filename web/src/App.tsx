import { useCallback,useEffect, useState } from 'react';
import { getProducts,updateProductPrice } from './api/productts';
import { PriceUpdateForm } from './components/PriceUpdateForm';
import { ApiError } from './api/http';
import { ProductTable } from './components/ProductTable';
import { RequestLog } from './components/RequestLog';
import type { ProductDto,RequestLogEntry } from './types/product';
import './App.css';

const PAGE_SIZE= 20;
const MAX_LOG_ENTRIES=20;


function App() {
  const [products, setProducts] = useState<ProductDto[]>([]);
  const [page,setPage] = useState(1);
  const [logs,setLogs] = useState<RequestLogEntry[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [selectedProductId,setSelectedProductId] = useState<number | null>(null);
  const [refreshKey,setRefreshKey] = useState(0);
  const selectedProduct= products.find((p) => p.id=== selectedProductId) ?? null;
  const addLog = useCallback((entry:RequestLogEntry) => {
    setLogs((previous) => [entry,...previous].slice(0,MAX_LOG_ENTRIES))
  },[])

  useEffect(() => {
    getProducts(page,PAGE_SIZE)
      .then((result) => {
        setProducts(result.data);
        addLog(result.log);
        setError(null);
      }

      )
      .catch((err: unknown) => {
        if(err   instanceof ApiError)
          addLog(err.log);

        setError(err instanceof Error ? err.message : 'Bilinmeyen bir hata oluştu')
        
      });
  }, [page,refreshKey,addLog]);

  const handlePriceUpdate = useCallback(async (productId:number,newPrice:number) => {
    try {
      const result = await updateProductPrice(productId,newPrice);
      addLog(result.log);
      setRefreshKey((key) => key + 1);
    } catch (error) {
      if (error instanceof ApiError) addLog(error.log);
      throw error;
    }
  },[addLog])

  return (
    <main>
      <h1>FlashShop - Cache Lab</h1>
      <div className='toolbar'>
        <button onClick={()=> setPage((p) => Math.max(1,p-1))} disabled={page === 1}>◀</button>
        <span>Sayfa {page}</span>
        <button onClick={() => setPage((p) => p + 1)}>▶</button>
      </div>
      {error && <p className='error'>{error}</p>}
      <PriceUpdateForm key={selectedProductId ?? 'none'} product={selectedProduct} onSubmit={handlePriceUpdate}></PriceUpdateForm>
      <ProductTable products={products} selectedId={selectedProductId} onSelect={(p) => setSelectedProductId(p.id)}></ProductTable>
      <h2>İstek Geçmişi</h2>
      <RequestLog entries={logs}></RequestLog>
    </main>
  )

 
}



export default App
