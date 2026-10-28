import { useEffect, useState } from 'react';
import { getProducts } from './api/productts';
import type { ProductDto } from './types/product';

function App() {
  const [products, setProducts] = useState<ProductDto[]>([]);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    getProducts()
      .then(setProducts)
      .catch((err: Error) => setError(err.message));
  }, []);

  if (error) {
    return <p>Hata: {error}</p>;
  }

  return (
    <ul>
      {products.map((p) => (
        <li key={p.id}>{p.name} - {p.price} TL ({p.category})</li>
      ))}
    </ul>
  );
}

export default App
