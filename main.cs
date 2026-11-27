#include <stdio.h>
#include <string.h>

#define MAX 100

// =====================================
// ESTRUTURA DOS PRODUTOS
// =====================================

typedef struct {
    int codigo;
    char nome[50];
    char categoria[30];
    float preco;
    int quantidade;
} Produto;

Produto produtos[MAX];
int totalProdutos = 0;

// =====================================
// 1. CADASTRAR PRODUTO
// =====================================

void cadastrarProduto() {

    if (totalProdutos >= MAX) {
        printf("\nLimite de produtos atingido!\n");
        return;
    }

    Produto novo;

    printf("\n===== CADASTRO DE PRODUTO =====\n");

    printf("Codigo: ");
    scanf("%d", &novo.codigo);

    for (int i = 0; i < totalProdutos; i++) {
        if (produtos[i].codigo == novo.codigo) {
            printf("Esse codigo ja existe!\n");
            return;
        }
    }

    printf("Nome: ");
    scanf(" %49[^\n]", novo.nome);

    printf("Categoria: ");
    scanf(" %29[^\n]", novo.categoria);

    printf("Preco: ");
    scanf("%f", &novo.preco);

    printf("Quantidade em estoque: ");
    scanf("%d", &novo.quantidade);

    if (novo.preco < 0 || novo.quantidade < 0) {
        printf("\nValores invalidos!\n");
        return;
    }

    produtos[totalProdutos] = novo;
    totalProdutos++;

    printf("\nProduto cadastrado com sucesso!\n");
}

// =====================================
// 2. LISTAR PRODUTOS
// =====================================

void listarProdutos() {

    if (totalProdutos == 0) {
        printf("\nNenhum produto cadastrado!\n");
        return;
    }

    printf("\n===== LISTA DE PRODUTOS =====\n");

    for (int i = 0; i < totalProdutos; i++) {

        printf("\nCodigo: %d", produtos[i].codigo);
        printf("\nNome: %s", produtos[i].nome);
        printf("\nCategoria: %s", produtos[i].categoria);
        printf("\nPreco: R$ %.2f", produtos[i].preco);
        printf("\nEstoque: %d\n", produtos[i].quantidade);
    }
}

// =====================================
// 3. BUSCA SEQUENCIAL POR CODIGO
// =====================================

void buscarPorCodigo() {

    int codigo;

    printf("\nDigite o codigo do produto: ");
    scanf("%d", &codigo);

    for (int i = 0; i < totalProdutos; i++) {

        if (produtos[i].codigo == codigo) {

            printf("\nProduto encontrado!\n");
            printf("Nome: %s\n", produtos[i].nome);
            printf("Preco: R$ %.2f\n", produtos[i].preco);
            printf("Estoque: %d\n", produtos[i].quantidade);

            return;
        }
    }

    printf("\nProduto nao encontrado!\n");
}

// =====================================
// 4. BUSCA SEQUENCIAL POR NOME
// =====================================

void buscarPorNome() {

    char nome[50];

    printf("\nDigite o nome do produto: ");
    scanf(" %49[^\n]", nome);

    for (int i = 0; i < totalProdutos; i++) {

        if (strcmp(produtos[i].nome, nome) == 0) {

            printf("\nProduto encontrado!\n");
            printf("Codigo: %d\n", produtos[i].codigo);
            printf("Categoria: %s\n", produtos[i].categoria);
            printf("Preco: R$ %.2f\n", produtos[i].preco);

            return;
        }
    }

    printf("\nProduto nao encontrado!\n");
}

// =====================================
// 5. SELECAO DO PRODUTO MAIS BARATO
// =====================================

void selecionarMaisBarato() {

    if (totalProdutos == 0) {
        printf("\nNenhum produto cadastrado!\n");
        return;
    }

    int menor = 0;

    for (int i = 1; i < totalProdutos; i++) {

        if (produtos[i].preco < produtos[menor].preco) {
            menor = i;
        }
    }

    printf("\n===== PRODUTO MAIS BARATO =====\n");
    printf("Nome: %s\n", produtos[menor].nome);
    printf("Preco: R$ %.2f\n", produtos[menor].preco);
}

// =====================================
// 6. SELECAO DO PRODUTO MAIS CARO
// =====================================

void selecionarMaisCaro() {

    if (totalProdutos == 0) {
        printf("\nNenhum produto cadastrado!\n");
        return;
    }

    int maior = 0;

    for (int i = 1; i < totalProdutos; i++) {

        if (produtos[i].preco > produtos[maior].preco) {
            maior = i;
        }
    }

    printf("\n===== PRODUTO MAIS CARO =====\n");
    printf("Nome: %s\n", produtos[maior].nome);
    printf("Preco: R$ %.2f\n", produtos[maior].preco);
}

// =====================================
// 7. ORDENACAO SELECTION SORT
// =====================================

void ordenarSelectionSort() {

    for (int i = 0; i < totalProdutos - 1; i++) {

        int menor = i;

        for (int j = i + 1; j < totalProdutos; j++) {

            if (produtos[j].preco < produtos[menor].preco) {
                menor = j;
            }
        }

        Produto temp = produtos[i];
        produtos[i] = produtos[menor];
        produtos[menor] = temp;
    }

    printf("\nOrdenacao Selection Sort realizada!\n");

    listarProdutos();
}

// =====================================
// 8. ORDENACAO BUBBLE SORT
// =====================================

void ordenarBubbleSort() {

    for (int i = 0; i < totalProdutos - 1; i++) {

        for (int j = 0; j < totalProdutos - i - 1; j++) {

            if (produtos[j].preco > produtos[j + 1].preco) {

                Produto temp = produtos[j];
                produtos[j] = produtos[j + 1];
                produtos[j + 1] = temp;
            }
        }
    }

    printf("\nOrdenacao Bubble Sort realizada!\n");

    listarProdutos();
}

// =====================================
// MENU PRINCIPAL
// =====================================

int main() {

    int opcao;

    do {

        printf("\n====================================\n");
        printf(" SISTEMA DE LOJA DE ELETRONICOS\n");
        printf("====================================\n");

        printf("1 - Cadastrar produto\n");
        printf("2 - Listar produtos\n");
        printf("3 - Buscar produto por codigo\n");
        printf("4 - Buscar produto por nome\n");
        printf("5 - Selecionar produto mais barato\n");
        printf("6 - Selecionar produto mais caro\n");
        printf("7 - Ordenar usando Selection Sort\n");
        printf("8 - Ordenar usando Bubble Sort\n");
        printf("0 - Sair\n");

        printf("\nEscolha uma opcao: ");
        scanf("%d", &opcao);

        switch (opcao) {

            case 1:
                cadastrarProduto();
                break;

            case 2:
                listarProdutos();
                break;

            case 3:
                buscarPorCodigo();
                break;

            case 4:
                buscarPorNome();
                break;

            case 5:
                selecionarMaisBarato();
                break;

            case 6:
                selecionarMaisCaro();
                break;

            case 7:
                ordenarSelectionSort();
                break;

            case 8:
                ordenarBubbleSort();
                break;

            case 0:
                printf("\nEncerrando o sistema...\n");
                break;

            default:
                printf("\nOpcao invalida!\n");
        }

    } while (opcao != 0);

    return 0;
}