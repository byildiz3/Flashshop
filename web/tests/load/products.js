import http from 'k6/http';
import {check} from 'k6';

export const options={
    vus:200,
    duration:'30s',
    insecureSkipTLSVerify:true
};

export default function(){
    const res= http.get('https://localhost:7021/api/products?page=1&pageSize=20')
    check(res,{'status 200': (r) => r.status===200});
}