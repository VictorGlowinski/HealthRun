<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Models\Paiement;

class PaiementController extends Controller
{
    public function index(Request $request)
    {
        // cette méthode permet de récupérer la liste des paiements et appel la méthode getPaiements
        // de la classe Paiement
        $keyword = $request->query('keyword');
        $paiements = Paiement::getPaiements($keyword);
        return response()->json($paiements);
    }
    public function store(Request $request)
    {
        // cette méthode permet de créer un paiement et appel la méthode createPaiement
        $paiement = Paiement::createPaiement($request->all());
        return response()->json($paiement, 201);
    }
    public function show($id)
    {
        // cette méthode permet de récupérer un paiement par son id et appel la méthode getPaiement
        $paiement = Paiement::getPaiement($id);
        if ($paiement) {
            return response()->json($paiement);
        } else {
            return response()->json(['message' => 'Paiement not found'], 404);
        }
    }
    public function update(Request $request, $id)
    {
        // cette méthode permet de mettre à jour un paiement et appel la méthode updatePaiement
        $paiement = Paiement::updatePaiement($id, $request->all());
        if ($paiement) {
            return response()->json($paiement);
        } else {
            return response()->json(['message' => 'Paiement not found'], 404);
        }
    }
    public function destroy($id)
    {
        // cette méthode permet de supprimer un paiement et appel la méthode deletePaiement
        $success = Paiement::deletePaiement($id);
        if ($success) {
            return response()->json(['message' => 'Paiement deleted']);
        } else {
            return response()->json(['message' => 'Paiement not found'], 404);
        }
    }
    
}
