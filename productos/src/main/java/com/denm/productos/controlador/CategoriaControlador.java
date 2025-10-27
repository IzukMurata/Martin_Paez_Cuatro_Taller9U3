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
import com.denm.productos.servicio.ICategoriaServicio;

@RestController
@RequestMapping("api/categoria")
public class CategoriaControlador {
	
	@Autowired
	private ICategoriaServicio servicio;
	
	@GetMapping
	public List<Categoria> listarCategoria(){
		return servicio.listarCategoria();
	}
	
	@PostMapping
	public Categoria insertarCategoria(@RequestBody Categoria categoria) {
		return servicio.insertarCategoria(categoria);
	}
	
	@GetMapping("/{id}")
	public Categoria editarCategoria(@PathVariable("id") int id) {
		return servicio.editarCategoria(id);
	}
	
	@PutMapping("/{id}")
	public ResponseEntity<?> actualizarCategoria(@PathVariable("id") int id, @RequestBody Categoria categoria) {
	    try {
	        categoria.setIdCategoria(id); 
	        Categoria categoriaActualizada = servicio.insertarCategoria(categoria);
	        return ResponseEntity.ok(categoriaActualizada);
	    } catch (Exception e) {
	        return ResponseEntity.status(HttpStatus.INTERNAL_SERVER_ERROR)
	                           .body("Error al actualizar categoría: " + e.getMessage());
	    }
	}
	
	@DeleteMapping("/{id}")
	public void eliminarCategoria(@PathVariable("id") int id) {
		servicio.eliminarCategoria(id);
	}

}
