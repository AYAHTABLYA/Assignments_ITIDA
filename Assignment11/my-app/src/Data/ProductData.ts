import type { Product } from "../Types/Product";
import shoesImg from "../assets/product2.png";
import glassesImg from "../assets/product1.png";

export const products :  Product[]=[

{id:1,name:"shoes",brand:"adidas",price:1000,image:shoesImg, inStock: true },
{id:2,name:"sunglasses",brand:"RayBan",price:1500,image:glassesImg, inStock: true }
];