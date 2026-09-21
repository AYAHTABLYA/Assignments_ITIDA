import { products } from "../../Data/ProductData";
import ProductCard from "./Product";


function ProductList(){

return (

<div className="product-list">
    { products.map ((product)=>(
<ProductCard key={product.id} product={product}/>

    ))

    }



</div>



);

}
export default ProductList;