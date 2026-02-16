#!/usr/bin/env python3
"""
Script to extract address data from NYC PAD (Property Address Directory) files
and convert to CSV format with columns: StreetAddress, City, Area, PostalCode, CountryCode
"""

import csv
import sys

# Borough code mapping
BOROUGH_MAP = {
    '1': 'Manhattan',
    '2': 'Bronx',
    '3': 'Brooklyn',
    '4': 'Queens',
    '5': 'Staten Island'
}

def clean_house_number(hn):
    """Clean house number by removing extra spaces"""
    if not hn:
        return None
    hn = hn.strip()
    return hn if hn else None

def clean_street_name(stname):
    """Clean street name by removing extra spaces"""
    if not stname:
        return None
    return stname.strip()

def build_street_address(lhnd, stname):
    """Build street address from house number and street name"""
    hn = clean_house_number(lhnd)
    sn = clean_street_name(stname)
    
    if not hn or not sn:
        return None
    
    # Combine house number and street name
    return f"{hn} {sn}"

def process_pad_data(input_file, output_file):
    """Process PAD ADR file and generate CSV output"""
    
    addresses = []
    
    print(f"Reading {input_file}...")
    
    with open(input_file, 'r', encoding='utf-8') as f:
        reader = csv.DictReader(f)
        
        for row_num, row in enumerate(reader, start=2):  # Start at 2 because row 1 is header
            if row_num % 100000 == 0:
                print(f"  Processed {row_num:,} rows...")
            
            # Get fields
            boro = row.get('boro', '').strip()
            lhnd = row.get('lhnd', '').strip()
            hhnd = row.get('hhnd', '').strip()
            stname = row.get('stname', '').strip()
            zipcode = row.get('zipcode', '').strip()
            addrtype = row.get('addrtype', '').strip()
            
            # Skip if no house number (NAPs, blank-wall frontages, etc.)
            if not lhnd or lhnd == '' or lhnd.isspace():
                continue
            
            # Skip pseudo-addresses (Q) and NAPs (N) - only include real addresses
            # Real addresses have addrtype as blank/empty or ' '
            if addrtype and addrtype not in ['', ' ']:
                # Include Q (pseudo-addresses) and V (vanity addresses) as they still have addresses
                if addrtype not in ['Q', 'V']:
                    continue
            
            # Build street address
            street_address = build_street_address(lhnd, stname)
            if not street_address:
                continue
            
            # Get borough name
            area = BOROUGH_MAP.get(boro, 'Unknown')
            
            # Skip if no zipcode
            if not zipcode or zipcode == '' or zipcode.isspace():
                continue
            
            # Create address record
            address = {
                'StreetAddress': street_address,
                'City': 'New York',
                'Area': area,
                'PostalCode': zipcode,
                'CountryCode': 'US'
            }
            
            addresses.append(address)
    
    print(f"\nFound {len(addresses):,} addresses with house numbers")
    print(f"Writing to {output_file}...")
    
    # Write to CSV
    fieldnames = ['StreetAddress', 'City', 'Area', 'PostalCode', 'CountryCode']
    
    with open(output_file, 'w', newline='', encoding='utf-8') as f:
        writer = csv.DictWriter(f, fieldnames=fieldnames)
        writer.writeheader()
        writer.writerows(addresses)
    
    print(f"Successfully wrote {len(addresses):,} addresses to {output_file}")

if __name__ == '__main__':
    input_file = 'pad_25d/bobaadr.txt'
    output_file = 'nyc_addresses.csv'
    
    if len(sys.argv) > 1:
        input_file = sys.argv[1]
    if len(sys.argv) > 2:
        output_file = sys.argv[2]
    
    try:
        process_pad_data(input_file, output_file)
    except Exception as e:
        print(f"Error: {e}", file=sys.stderr)
        sys.exit(1)
