package com.denm.productos.controlador;

import java.util.List;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import com.denm.productos.modelo.entidad.Categoria;
import com.denm.productos.modelo.entidad.Producto;
import com.denm.productos.servicio.ICategoriaServicio;
import com.denm.productos.servicio.IProductosServicio;

@RestController
@RequestMapping("/api/producto")
public class ProductoControlador {
	
	@Autowired
	private IProductosServicio servicio;
	
	@Autowired
	private ICategoriaServicio servicioCategoria;
	
	@GetMapping
	public List<Producto> listarProducto(){
		return servicio.listarProducto();
	}
	
	@PostMapping
	public Producto insertarProducto(@RequestBody Producto producto) {
		if(producto.getFkIdProduto() !=null && producto.getFkIdProduto().getIdCategoria() > 0) {
			Categoria categoria = servicioCategoria.editarCategoria(
					      producto.getFkIdProduto().getIdCategoria());
			if(categoria != null) {
				producto.setFkIdProduto(categoria);
			}else {
				throw new RuntimeException(
						"LA CATEGORIA con Id:"+producto.getFkIdProduto().getIdCategoria()+
						" no existe");
			}
		}else {
			throw new RuntimeException("El rol es obligatorio");
		}
		return servicio.insertarProducto(producto);
	}
	
	@GetMapping("/{id}")
	public Producto editarProducto(@PathVariable("id") int id) {
		return servicio.editarProducto(id);
	}
	
	@PutMapping("/{id}")
	public ResponseEntity<?> actualizarProducto(@PathVariable("id") int id, @RequestBody Producto producto) {
	    try {
	        if (id != producto.getIdProduto()) {
	            return ResponseEntity.badRequest().body("El ID del producto no coincide");
	        }
	        
	        if (producto.getFkIdProduto() != null && producto.getFkIdProduto().getIdCategoria() > 0) {
	            Categoria categoria = servicioCategoria.editarCategoria(
	                    producto.getFkIdProduto().getIdCategoria());
	            if (categoria != null) {
	                producto.setFkIdProduto(categoria);
	            } else {
	                return ResponseEntity.badRequest()
	                    .body("La categoría no existe");
	            }
	        }
	        
	        Producto productoActualizado = servicio.actualizarProducto(producto);
	        return ResponseEntity.ok(productoActualizado);
	        
	    } catch (Exception e) {
	        return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR)
	                           .body("Error al actualizar producto: " + e.getMessage());
	    }
	}
	
	@DeleteMapping("/{id}")
	public ResponseEntity<String> eliminarProducto(@PathVariable("id") int id) { 
	    try {
	        servicio.eliminarProducto(id);
	        return ResponseEntity.ok("Producto eliminado exitosamente");
	    } catch (Exception e) {
	        return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR)
	                           .body("Error al eliminar producto: " + e.getMessage());
	    }
	}

}
