import http  from "k6/http";

export const options={
    vus:30,
    duration:'60s',
    insecureSkipTLSVerify:true
}

export default function(){
    const id = Math.floor(Math.random() * 100000) + 1;
    http.get(`https://localhost:7021/api/products/${id}`);
}