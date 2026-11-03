import http from 'k6/http';
import {check} from 'k6';

const CART_ID='11111111-1111-1111-1111-111111111111';
const PRODUCT_ID='42'

export const options = {
    scenarios: {
        race: {
            executor: 'shared-iterations',
            vus:20,
            iterations: 20,
            maxDuration: '30s'
        }
    },
    insecureSkipTLSVerify: true
};

export default function(){
    const res = http.post(`https://localhost:7021/api/cart/items/${PRODUCT_ID}/increment`,null,{headers:{'X-Cart-Id': CART_ID}});
    check(res, {'204 (eklendi)': (r) => r.status === 204,'400 (limit)': (r) => r.status === 400})
}
