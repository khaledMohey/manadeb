export interface Product {
  id: number
  name: string
  code: string
  currentQuantity: number
  salePrice: number
  purchasePrice: number
  unit: string
  minimumStock: number
  isLowStock: boolean
  notes?: string
  /** قيمة البيع للمخزون من الدفعات المتبقية */
  inventorySaleValue?: number
  /** قيمة التكلفة للمخزون من الدفعات المتبقية */
  inventoryCostValue?: number
}

export interface ProductForm {
  name: string
  code: string
  currentQuantity: number
  salePrice: number
  purchasePrice: number
  unit: string
  minimumStock: number
  notes?: string
}

export interface RawMaterial {
  id: number
  name: string
  code: string
  currentQuantity: number
  unit: string
  notes?: string
}

export interface RawMaterialForm {
  name: string
  code: string
  currentQuantity: number
  unit: string
  notes?: string
}

export interface ProductBatchMaterial {
  rawMaterialId: number
  rawMaterialName: string
  rawMaterialUnit: string
  quantity: number
}

export interface ProductBatch {
  id: number
  productId: number
  productName: string
  batchNumber: string
  quantity: number
  remainingQuantity: number
  unitCost: number
  salePrice: number
  productionDate: string
  notes?: string
  materials: ProductBatchMaterial[]
}

export interface ProductBatchCreate {
  quantity: number
  unitCost: number
  salePrice: number
  productionDate?: string
  notes?: string
  consumeRawMaterials: boolean
  materials: { rawMaterialId: number; quantity: number }[]
}

export interface Representative {
  id: number
  name: string
  phone?: string
  address?: string
  hourlyRate: number
  isActive: boolean
  username?: string
  hasLogin?: boolean
}

export interface Customer {
  id: number
  name: string
  phone?: string
  address?: string
  balance: number
  creditLimit: number
  isActive: boolean
  notes?: string
}

export interface AuthUser {
  token: string
  username: string
  displayName: string
  role: 'Admin' | 'Representative' | string
  representativeId?: number | null
  expiresAt: string
}

export interface RepresentativeStock {
  id: number
  productId: number
  productName: string
  productCode: string
  unit: string
  productBatchId?: number | null
  batchNumber?: string | null
  quantity: number
  unitCost: number
  salePrice: number
}

export interface InvoiceListItem {
  id: number
  invoiceNumber: string
  invoiceDate: string
  customerId: number
  customerName: string
  representativeId?: number | null
  representativeName?: string | null
  subTotal: number
  discount: number
  total: number
  paidAmount: number
  remaining: number
  paymentMethod: number
  paymentMethodLabel: string
  status: string
  notes?: string
  items: {
    productId: number
    productName: string
    quantity: number
    unitPrice: number
    totalPrice: number
  }[]
}

export interface Dashboard {
  totalSalesToday: number
  totalCollectionsToday: number
  totalProfitToday: number
  activeRepresentatives: number
  lowStockProductsCount: number
  openDeliveriesCount: number
  totalCustomerDebt: number
  lowStockProducts: Product[]
}

export interface Delivery {
  id: number
  deliveryNumber: string
  representativeId: number
  representativeName: string
  deliveryDate: string
  totalValue: number
  collectedAmount: number
  status: string
  items: DeliveryItem[]
}

export interface DeliveryItem {
  productId: number
  productName: string
  quantity: number
  unitPrice: number
  totalPrice: number
}

export interface RepSummary {
  representativeId: number
  representativeName: string
  totalDelivered: number
  totalSold: number
  totalReturned: number
  totalCollected: number
  remainingOnRep: number
}

export interface StatementLine {
  date: string
  type: string
  reference: string
  debit: number
  credit: number
  balance: number
}

export interface AttendanceRecord {
  id: number
  representativeId: number
  representativeName: string
  workDate: string
  checkIn?: string
  checkOut?: string
  workHours: number
  hourlyRate: number
  dailyEarnings: number
}

export interface AttendanceSummary {
  representativeId: number
  representativeName: string
  year: number
  month: number
  totalHours: number
  totalAmount: number
  unpaidHours: number
  unpaidAmount: number
  workDays: number
  isPaid: boolean
  paidDate?: string
}

export interface ProfitLoss {
  from: string
  to: string
  totalSales: number
  totalCost: number
  grossProfit: number
  totalExpenses: number
  netProfit: number
  repSales: number
  customerSales: number
}

export interface SalesReport {
  date: string
  source: string
  customerOrRep: string
  amount: number
  reference?: string
}

export interface InventoryMovement {
  date: string
  productName: string
  type: string
  quantity: number
  before: number
  after: number
  reference?: string
}

export interface ChartPoint {
  label: string
  value: number
}

export interface ReportsChart {
  salesByDay: ChartPoint[]
  salesBySource: ChartPoint[]
  profitBreakdown: ChartPoint[]
}

export interface RepSettlementLine {
  productName: string
  deliveredQty: number
  returnedQty: number
  soldQty: number
  unitPrice: number
  lineTotal: number
}

export interface RepSettlementReport {
  deliveryId: number
  deliveryNumber: string
  representativeName: string
  deliveryDate: string
  settlementDate?: string
  status: string
  totalDelivered: number
  soldValue: number
  returnedValue: number
  collectedAmount: number
  shortageOrSurplus: number
  remainingOnRep: number
  lines: RepSettlementLine[]
}
